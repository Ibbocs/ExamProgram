using System.Data;
using ExamProgram.Domain.Models.Configs;
using ExamProgram.MsSql.DbContexts;
using ExamProgram.MsSql.Implementations.Repositories;
using ExamProgram.Repository.Abstractions;
using ExamProgram.Repository.Abstractions.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;

namespace ExamProgram.MsSql.Implementations.UnitOfWorks;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly Lazy<IDbConnection> _lazyConnection;
    private IDbTransaction? _transaction;
    private IDbContextTransaction? _efTransaction;
    private readonly ExamProgramDbContext _context;
    private LessonRepository? _lessonRepository;
    private StudentRepository? _studentRepository;
    private ExamRepository? _examRepository;

    public UnitOfWork(ExamProgramConfigs configs, ExamProgramDbContext context)
    {
        _context = context;
        _lazyConnection = new Lazy<IDbConnection>(() =>
        {
            var conn = new SqlConnection(configs.ToString());
            conn.Open();
            return conn;
        });
    }

    public IDbConnection Connection => _lazyConnection.Value;

    public ILessonRepository LessonRepository =>
        _lessonRepository ??= new LessonRepository(_lazyConnection, _context, _transaction);

    public IStudentRepository StudentRepository =>
        _studentRepository ??= new StudentRepository(_lazyConnection, _context, _transaction);

    public IExamRepository ExamRepository =>
        _examRepository ??= new ExamRepository(_lazyConnection, _context, _transaction);


    public int Commit() => _context.SaveChanges();

    public async Task<int> CommitAsync() => await _context.SaveChangesAsync();

    public void BeginTransaction(bool isDapper = false)
    {
        if (isDapper)
            _transaction ??= Connection.BeginTransaction();
        else
            _efTransaction ??= _context.Database.BeginTransaction();
    }

    public void RollbackTransaction(bool isDapper = false)
    {
        if (isDapper)
            _transaction?.Rollback();
        else
            _efTransaction?.Rollback();
        DisposeTransactions(isDapper);
    }

    private void DisposeTransactions(bool isDapper = false)
    {
        if (isDapper)
        {
            _transaction?.Dispose();
            _transaction = null;
        }
        else
        {
            _efTransaction?.Dispose();
            _efTransaction = null;
        }
    }

    public void CommitTransaction(bool isDapper = false)
    {
        try
        {
            if (isDapper)
                _transaction?.Commit();
            else
                _efTransaction?.Commit();
        }
        catch
        {
            RollbackTransaction(isDapper);
            throw;
        }
        finally
        {
            DisposeTransactions(isDapper);
        }
    }

    public void Dispose()
    {
        DisposeTransactions(isDapper: true); // Dapper
        DisposeTransactions(isDapper: false); // EF Core

        if (_lazyConnection.IsValueCreated)
            _lazyConnection.Value.Dispose();

        _context.Dispose();
    }
}
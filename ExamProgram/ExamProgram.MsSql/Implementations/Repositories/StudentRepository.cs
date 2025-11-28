using System.Data;
using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;
using ExamProgram.MsSql.DbContexts;
using ExamProgram.Repository.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamProgram.MsSql.Implementations.Repositories;

public class StudentRepository(
    Lazy<IDbConnection> connection,
    ExamProgramDbContext context,
    IDbTransaction? transaction) : BaseSqlRepository(connection, context, transaction), IStudentRepository
{
    public async Task<Student> GetByIdAsync(int id, bool isTracking = false)
    {
        var query = Context.Students.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(x => x.Id == id) ?? new Student();
    }

    public async Task<IEnumerable<Student>> GetAllAsync(bool isTracking = false)
    {
        var query = Context.Students.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.ToListAsync();
    }

    public async Task AddAsync(Student entity)
    {
        await Context.Students.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<Student> entities)
    {
        await Context.Students.AddRangeAsync(entities);
    }

    public void Update(Student entity)
    {
        Context.Students.Update(entity);
    }

    public void UpdateRange(IEnumerable<Student> entities)
    {
        Context.Students.UpdateRange(entities);
    }

    public void Remove(Student entity)
    {
        Context.Students.Remove(entity);
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await Context.Students.FindAsync(id);
        if (entity != null)
            Context.Students.Remove(entity);
    }

    public async Task<List<Student>> GetAsync(Expression<Func<Student, bool>> predicate,
        bool isTracking = false)
    {
        var query = Context.Students.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<(List<Student> Items, long Count)> FilteredStudentsAsync(
        StudentFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false)
    {
        var query = isTracking
            ? Context.Students.AsQueryable()
            : Context.Students.AsNoTracking();

        if (logicType == FilterLogicType.And)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (filter.StudentNumber.HasValue)
                query = query.Where(x => x.StudentNumber == filter.StudentNumber.Value);

            if (!string.IsNullOrWhiteSpace(filter.FirstName))
                query = query.Where(x => x.FirstName.Contains(filter.FirstName.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.LastName))
                query = query.Where(x => x.LastName.ToLower().Contains(filter.LastName.ToLower()));

            if (filter.GradeLevel.HasValue)
                query = query.Where(x => x.GradeLevel == filter.GradeLevel.Value);
        }

        else if (logicType == FilterLogicType.Or)
        {
            query = query.Where(x =>
                (filter.Id.HasValue && x.Id == filter.Id) ||
                (filter.StudentNumber.HasValue && x.StudentNumber == filter.StudentNumber) ||
                (filter.GradeLevel.HasValue && x.GradeLevel == filter.GradeLevel) ||
                (!string.IsNullOrWhiteSpace(filter.FirstName) &&
                 x.FirstName.ToLower().Contains(filter.FirstName.ToLower())) ||
                (!string.IsNullOrWhiteSpace(filter.LastName) &&
                 x.LastName.ToLower().Contains(filter.LastName.ToLower()))
            );
        }

        var totalCount = await query.CountAsync();

        query = query.OrderBy(x => x.Id);

        if (pageNumber.HasValue && pageSize.HasValue && pageNumber > 0 && pageSize > 0)
            query = query.Skip((pageNumber.Value - 1) * pageSize.Value).Take(pageSize.Value);

        var items = await query.ToListAsync();

        return (items, totalCount);
    }
}
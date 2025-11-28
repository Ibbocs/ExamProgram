using System.Data;
using Dapper;
using ExamProgram.MsSql.DbContexts;

namespace ExamProgram.MsSql;

public class BaseSqlRepository(
    Lazy<IDbConnection> connection,
    ExamProgramDbContext context,
    IDbTransaction? transaction)
{
    protected readonly ExamProgramDbContext Context = context;

    protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
    {
        var con = connection.Value;
        var queryResult = await con.QueryAsync<T>(sql, parameters, transaction);
        con.Close();
        return queryResult;
    }

    protected async Task<int> ExecuteAsync(string sql, object? parameters = null)
    {
        var con = connection.Value;
        var queryResult = await con.ExecuteAsync(sql, parameters, transaction);
        con.Close();
        return queryResult;
    }
}
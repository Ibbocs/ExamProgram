using System.Data;
using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;
using ExamProgram.MsSql.DbContexts;
using ExamProgram.Repository.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamProgram.MsSql.Implementations.Repositories;

public class ExamRepository(
    Lazy<IDbConnection> connection,
    ExamProgramDbContext context,
    IDbTransaction? transaction) : BaseSqlRepository(connection, context, transaction), IExamRepository
{
    public async Task<Exam> GetByIdAsync(int id, bool isTracking = false)
    {
        var query = Context.Exams.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(x => x.Id == id) ?? new Exam();
    }

    public async Task<IEnumerable<Exam>> GetAllAsync(bool isTracking = false)
    {
        var query = Context.Exams.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.ToListAsync();
    }

    public async Task AddAsync(Exam entity)
    {
        await Context.Exams.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<Exam> entities)
    {
        await Context.Exams.AddRangeAsync(entities);
    }

    public void Update(Exam entity)
    {
        Context.Exams.Update(entity);
    }

    public void UpdateRange(IEnumerable<Exam> entities)
    {
        Context.Exams.UpdateRange(entities);
    }

    public void Remove(Exam entity)
    {
        Context.Exams.Remove(entity);
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await Context.Exams.FindAsync(id);
        if (entity != null)
            Context.Exams.Remove(entity);
    }

    public async Task<List<Exam>> GetAsync(Expression<Func<Exam, bool>> predicate,
        bool isTracking = false)
    {
        var query = Context.Exams.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<(List<Exam> Items, long Count)> FilteredExamsAsync(
        ExamFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false)
    {
        var query = isTracking
            ? Context.Exams.Include(x => x.Lesson).
                Include(x => x.Student)
                .AsQueryable()
            : Context.Exams.Include(x => x.Lesson)
                .Include(x => x.Student)
                .AsNoTracking();

        if (logicType == FilterLogicType.And)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (filter.LessonId.HasValue)
                query = query.Where(x => x.LessonId == filter.LessonId.Value);

            if (filter.StudentId.HasValue)
                query = query.Where(x => x.StudentId == filter.StudentId.Value);

            if (filter.Score.HasValue)
                query = query.Where(x => x.Score == filter.Score.Value);

            if (filter.StudentNumber.HasValue)
                query = query.Where(x => x.Student.StudentNumber == filter.StudentNumber.Value);

            if (filter.ExamDate.HasValue)
                query = query.Where(x => x.ExamDate == filter.ExamDate.Value);

            if (!string.IsNullOrWhiteSpace(filter.LessonCode))
                query = query.Where(x => x.Lesson.LessonCode.Contains(filter.LessonCode.ToLower()));
        }
        else if (logicType == FilterLogicType.Or &&
                 (filter.Id.HasValue || filter.LessonId.HasValue || filter.StudentId.HasValue ||
                  filter.Score.HasValue || filter.StudentNumber.HasValue || filter.ExamDate.HasValue ||
                  !string.IsNullOrWhiteSpace(filter.LessonCode)))
        {
            query = query.Where(x =>
                (filter.Id.HasValue && x.Id == filter.Id) ||
                (filter.LessonId.HasValue && x.LessonId == filter.LessonId) ||
                (filter.StudentId.HasValue && x.StudentId == filter.StudentId) ||
                (filter.Score.HasValue && x.Score == filter.Score) ||
                (filter.StudentNumber.HasValue && x.Student.StudentNumber == filter.StudentNumber) ||
                (filter.Score.HasValue && x.Score == filter.Score) ||
                (filter.ExamDate.HasValue && x.ExamDate == filter.ExamDate) ||
                (!string.IsNullOrWhiteSpace(filter.LessonCode) &&
                 x.Lesson.LessonCode.ToLower().Contains(filter.LessonCode.ToLower()))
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
using System.Data;
using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;
using ExamProgram.MsSql.DbContexts;
using ExamProgram.Repository.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamProgram.MsSql.Implementations.Repositories;

public class LessonRepository(
    Lazy<IDbConnection> connection,
    ExamProgramDbContext context,
    IDbTransaction? transaction) : BaseSqlRepository(connection, context, transaction), ILessonRepository
{
    public async Task<Lesson> GetByIdAsync(int id, bool isTracking = false)
    {
        var query = Context.Lessons.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(x => x.Id == id) ?? new Lesson();
    }

    public async Task<IEnumerable<Lesson>> GetAllAsync(bool isTracking = false)
    {
        var query = Context.Lessons.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query.ToListAsync();
    }

    public async Task AddAsync(Lesson entity)
    {
        await Context.Lessons.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<Lesson> entities)
    {
        await Context.Lessons.AddRangeAsync(entities);
    }

    public void Update(Lesson entity)
    {
        Context.Lessons.Update(entity);
    }

    public void UpdateRange(IEnumerable<Lesson> entities)
    {
        Context.Lessons.UpdateRange(entities);
    }

    public void Remove(Lesson entity)
    {
        Context.Lessons.Remove(entity);
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await Context.Lessons.FindAsync(id);
        if (entity != null)
            Context.Lessons.Remove(entity);
    }

    public async Task<List<Lesson>> GetAsync(Expression<Func<Lesson, bool>> predicate,
        bool isTracking = false)
    {
        var query = Context.Lessons.AsQueryable();

        if (!isTracking)
            query = query.AsNoTracking();

        return await query
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<(List<Lesson> Items, long Count)> FilteredLessonsAsync(
        LessonFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false)
    {
        var query = isTracking
            ? Context.Lessons.AsQueryable()
            : Context.Lessons.AsNoTracking();

        if (logicType == FilterLogicType.And)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (!string.IsNullOrWhiteSpace(filter.LessonCode))
                query = query.Where(x => x.LessonCode.Contains(filter.LessonCode.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.LessonName))
                query = query.Where(x => x.LessonName.ToLower().Contains(filter.LessonName.ToLower()));

            if (filter.GradeLevel.HasValue)
                query = query.Where(x => x.GradeLevel == filter.GradeLevel.Value);

            if (!string.IsNullOrWhiteSpace(filter.TeacherFirstName))
                query = query.Where(x => x.TeacherFirstName.ToLower().Contains(filter.TeacherFirstName.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.TeacherLastName))
                query = query.Where(x => x.TeacherLastName.ToLower().Contains(filter.TeacherLastName.ToLower()));
        }

        else if (logicType == FilterLogicType.Or)
        {
            query = query.Where(x =>
                (filter.Id.HasValue && x.Id == filter.Id) ||
                (filter.GradeLevel.HasValue && x.GradeLevel == filter.GradeLevel) ||
                (!string.IsNullOrWhiteSpace(filter.LessonCode) && x.LessonCode == filter.LessonCode) ||
                (!string.IsNullOrWhiteSpace(filter.LessonName) &&
                 x.LessonName.ToLower().Contains(filter.LessonName.ToLower())) ||
                (!string.IsNullOrWhiteSpace(filter.TeacherFirstName) &&
                 x.TeacherFirstName.ToLower().Contains(filter.TeacherFirstName.ToLower()) ||
                 (!string.IsNullOrWhiteSpace(filter.TeacherLastName) &&
                  x.TeacherLastName.ToLower().Contains(filter.TeacherLastName.ToLower())))
            );
        }

        var totalCount = await query.CountAsync();

        query = query.OrderBy(x => x.LessonName);

        if (pageNumber.HasValue && pageSize.HasValue && pageNumber > 0 && pageSize > 0)
            query = query.Skip((pageNumber.Value - 1) * pageSize.Value).Take(pageSize.Value);

        var items = await query.ToListAsync();

        return (items, totalCount);
    }
}
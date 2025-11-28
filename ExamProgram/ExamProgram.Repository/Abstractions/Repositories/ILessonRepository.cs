using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;

namespace ExamProgram.Repository.Abstractions.Repositories;

public interface ILessonRepository
{
    Task<Lesson> GetByIdAsync(int id, bool isTracking = false);
    Task<IEnumerable<Lesson>> GetAllAsync(bool isTracking = false);
    Task AddAsync(Lesson entity);
    Task AddRangeAsync(IEnumerable<Lesson> entities);
    void UpdateRange(IEnumerable<Lesson> entities);
    void Update(Lesson entity);
    Task DeleteAsync(long id);
    void Remove(Lesson entity);

    Task<List<Lesson>> GetAsync(Expression<Func<Lesson, bool>> predicate,
        bool isTracking = false);

    Task<(List<Lesson> Items, long Count)> FilteredLessonsAsync(
        LessonFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false);
}
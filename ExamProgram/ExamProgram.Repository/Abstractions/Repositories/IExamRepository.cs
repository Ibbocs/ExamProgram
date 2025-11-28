using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;

namespace ExamProgram.Repository.Abstractions.Repositories;

public interface IExamRepository
{
    Task<Exam> GetByIdAsync(int id, bool isTracking = false);
    Task<IEnumerable<Exam>> GetAllAsync(bool isTracking = false);
    Task AddAsync(Exam entity);
    Task AddRangeAsync(IEnumerable<Exam> entities);
    void UpdateRange(IEnumerable<Exam> entities);
    void Update(Exam entity);
    Task DeleteAsync(long id);
    void Remove(Exam entity);

    Task<List<Exam>> GetAsync(Expression<Func<Exam, bool>> predicate,
        bool isTracking = false);

    Task<(List<Exam> Items, long Count)> FilteredExamsAsync(
        ExamFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false);
}
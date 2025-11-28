using System.Linq.Expressions;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Domain.Models.Enums.Filters;

namespace ExamProgram.Repository.Abstractions.Repositories;

public interface IStudentRepository
{
    Task<Student> GetByIdAsync(int id, bool isTracking = false);
    Task<IEnumerable<Student>> GetAllAsync(bool isTracking = false);
    Task AddAsync(Student entity);
    Task AddRangeAsync(IEnumerable<Student> entities);
    void UpdateRange(IEnumerable<Student> entities);
    void Update(Student entity);
    Task DeleteAsync(long id);
    void Remove(Student entity);

    Task<List<Student>> GetAsync(Expression<Func<Student, bool>> predicate,
        bool isTracking = false);

    Task<(List<Student> Items, long Count)> FilteredStudentsAsync(
        StudentFilter filter,
        FilterLogicType logicType = FilterLogicType.And,
        int? pageNumber = null,
        int? pageSize = null,
        bool isTracking = false);
}
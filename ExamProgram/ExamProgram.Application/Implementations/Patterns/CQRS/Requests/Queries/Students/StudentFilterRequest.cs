using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Students;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Enums.Filters;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Students;

public class StudentFilterRequest(
    int? id,
    int? pageNumber,
    int? pageSize,
    int? studentNumber,
    decimal? gradeLevel,
    string? firstName,
    string? lastName,
    FilterLogicType filterLogic = FilterLogicType.And) : IRequest<Response<StudentFilterResponse>>
{
    public StudentFilterRequest() : this(null, null, null, null, null,
        null, null)
    {
    }

    public int? Id { get; set; } = id;
    public int? StudentNumber { get; set; } = studentNumber;
    public decimal? GradeLevel { get; set; } = gradeLevel;
    public string? FirstName { get; set; } = firstName;
    public string? LastName { get; set; } = lastName;
    public int? PageNumber { get; set; } = pageNumber;
    public int? PageSize { get; set; } = pageSize;
    public FilterLogicType FilterLogic { get; set; } = filterLogic;

    public StudentFilter ToStudentFilter()
        => new StudentFilter()
        {
            Id = Id,
            StudentNumber = StudentNumber,
            GradeLevel = GradeLevel,
            FirstName = FirstName,
            LastName = LastName,
        };
}
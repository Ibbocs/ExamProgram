using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Lessons;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Enums.Filters;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Lessons;

public class LessonFilterRequest(
    int? id,
    int? pageNumber,
    int? pageSize,
    string? lessonName,
    string? lessonCode,
    decimal? gradeLevel,
    string? teacherFirstName,
    string? teacherLastName,
    FilterLogicType filterLogic = FilterLogicType.And) : IRequest<Response<LessonFilterResponse>>
{
    public LessonFilterRequest() : this(null, null, null, null, null,
        null, null, null)
    {
    }

    public int? Id { get; set; } = id;
    public string? LessonName { get; set; } = lessonName;
    public string? LessonCode { get; set; } = lessonCode;
    public decimal? GradeLevel { get; set; } = gradeLevel;
    public string? TeacherFirstName { get; set; } = teacherFirstName;
    public string? TeacherLastName { get; set; } = teacherLastName;
    public int? PageNumber { get; set; } = pageNumber;
    public int? PageSize { get; set; } = pageSize;
    public FilterLogicType FilterLogic { get; set; } = filterLogic;

    public LessonFilter ToLessonFilter()
        => new LessonFilter()
        {
            Id = Id,
            LessonName = LessonName,
            LessonCode = LessonCode,
            GradeLevel = GradeLevel,
            TeacherFirstName = TeacherFirstName,
            TeacherLastName = TeacherLastName,
        };
}
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Lessons;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.Filters;
using ExamProgram.Domain.Models.Enums.Filters;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Exams;

public class ExamFilterRequest(
    int? id,
    int? pageNumber,
    int? pageSize,
    int? lessonId,
    int? studentId,
    DateTime? examDate,
    decimal? score,
    int? studentNumber,
    string? lessonCode,
    FilterLogicType filterLogic = FilterLogicType.And) : IRequest<Response<ExamFilterResponse>>
{
    public ExamFilterRequest() : this(null, null, null, null, null,
        null, null, null, null)
    {
    }

    public int? Id { get; set; } = id;
    public int? LessonId { get; set; } = lessonId;
    public int? StudentId { get; set; } = studentId;
    public DateTime? ExamDate { get; set; } = examDate;
    public decimal? Score { get; set; } = score;
    public int? StudentNumber { get; set; } = studentNumber;
    public string? LessonCode { get; set; } = lessonCode;
    public int? PageNumber { get; set; } = pageNumber;
    public int? PageSize { get; set; } = pageSize;
    public FilterLogicType FilterLogic { get; set; } = filterLogic;

    public ExamFilter ToExamFilter()
        => new ExamFilter()
        {
            Id = Id,
            LessonId = LessonId,
            StudentId = StudentId,
            ExamDate = ExamDate,
            Score = Score,
            StudentNumber = StudentNumber,
            LessonCode = LessonCode
        };
}
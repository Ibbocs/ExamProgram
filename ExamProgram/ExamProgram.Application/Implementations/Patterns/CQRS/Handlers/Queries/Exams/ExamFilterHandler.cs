using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Exams;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.FilterResults;
using ExamProgram.Repository.Abstractions;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Queries.Exams;

public class ExamFilterHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<ExamFilterRequest, Response<ExamFilterResponse>>
{
    public async Task<Response<ExamFilterResponse>> Handle(ExamFilterRequest request,
        CancellationToken cancellationToken)
    {
        var filteredResult =
            await unitOfWork.ExamRepository.FilteredExamsAsync(request.ToExamFilter(),
                request.FilterLogic, request.PageNumber, request.PageSize);

        var items = filteredResult.Items
            .Select(x => new FilteredExamDto(x.Id, x.LessonId, x.StudentId, x.ExamDate, x.Score,
                new FilteredLessonDto(x.Lesson.Id, x.Lesson.LessonCode, x.Lesson.LessonName, x.Lesson.GradeLevel,
                    x.Lesson.TeacherFirstName, x.Lesson.TeacherLastName),
                new FilteredStudentDto(x.Student.Id, x.Student.StudentNumber, x.Student.GradeLevel, x.Student.FirstName,
                    x.Student.LastName)))
            .ToList();

        return new Response<ExamFilterResponse>
        {
            Data = new ExamFilterResponse
            {
                FilteredExamsDto = items,
                TotalCount = filteredResult.Count
            },
            StatusCode = (int)HttpStatusCode.OK
        };
    }
}
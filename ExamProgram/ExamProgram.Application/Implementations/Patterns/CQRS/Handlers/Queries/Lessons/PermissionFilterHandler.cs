using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Lessons;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Lessons;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.FilterResults;
using ExamProgram.Repository.Abstractions;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Queries.Lessons;

public class LessonFilterHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<LessonFilterRequest, Response<LessonFilterResponse>>
{
    public async Task<Response<LessonFilterResponse>> Handle(LessonFilterRequest request,
        CancellationToken cancellationToken)
    {
        var filteredResult =
            await unitOfWork.LessonRepository.FilteredLessonsAsync(request.ToLessonFilter(),
                request.FilterLogic, request.PageNumber, request.PageSize);

        var items = filteredResult.Items
            .Select(x => new FilteredLessonDto(x.Id, x.LessonCode, x.LessonName, x.GradeLevel, x.TeacherFirstName,
                x.TeacherLastName))
            .ToList();

        return new Response<LessonFilterResponse>
        {
            Data = new LessonFilterResponse
            {
                FilteredLessonsDto = items,
                TotalCount = filteredResult.Count
            },
            StatusCode = (int)HttpStatusCode.OK
        };
    }
}
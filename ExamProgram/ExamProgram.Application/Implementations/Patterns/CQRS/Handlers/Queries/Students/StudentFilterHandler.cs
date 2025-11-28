using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Students;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Students;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.DTOs.FilterResults;
using ExamProgram.Repository.Abstractions;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Queries.Students;

public class StudentFilterHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<StudentFilterRequest, Response<StudentFilterResponse>>
{
    public async Task<Response<StudentFilterResponse>> Handle(StudentFilterRequest request,
        CancellationToken cancellationToken)
    {
        var filteredResult =
            await unitOfWork.StudentRepository.FilteredStudentsAsync(request.ToStudentFilter(),
                request.FilterLogic, request.PageNumber, request.PageSize);

        var items = filteredResult.Items
            .Select(x => new FilteredStudentDto(x.Id, x.StudentNumber, x.GradeLevel, x.FirstName, x.LastName))
            .ToList();

        return new Response<StudentFilterResponse>
        {
            Data = new StudentFilterResponse
            {
                FilteredStudentsDto = items,
                TotalCount = filteredResult.Count
            },
            StatusCode = (int)HttpStatusCode.OK
        };
    }
}
using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.Rules;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Students;

public class DeleteStudentHandler(
    ILogger<DeleteStudentHandler> logger,
    IUnitOfWork unitOfWork,
    StudentRule lessonRule)
    : IRequestHandler<DeleteStudentRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(DeleteStudentRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckEmptyModel)
            return new Response<BaseResponse>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Empty Request Model"]
            };

        try
        {
            var result = await lessonRule.StudentMustBeExist(request.Id, true);
            if (!result.Success)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Student Cannot be Found"]
                };

            unitOfWork.StudentRepository.Remove(result.Entity);
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Student Cannot be Deleted"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.OK,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Student Delete Successfully"
                }
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message, ex.InnerException);
            logger.LogError(ex, "Unknown Error");
            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Errors = ["Unknown Error", ex.Message]
            };
        }
    }
}
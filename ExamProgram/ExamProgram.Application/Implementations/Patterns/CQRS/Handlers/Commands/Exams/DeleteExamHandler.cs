using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.Rules;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Exams;

public class DeleteExamHandler(
    ILogger<DeleteExamHandler> logger,
    IUnitOfWork unitOfWork,
    ExamRule examRule)
    : IRequestHandler<DeleteExamRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(DeleteExamRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckEmptyModel)
            return new Response<BaseResponse>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Empty Request Model"]
            };

        try
        {
            var result = await examRule.ExamMustBeExist(request.Id, true);
            if (!result.Success)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Exam Cannot be Found"]
                };

            unitOfWork.ExamRepository.Remove(result.Entity);
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Exam Cannot be Deleted"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.OK,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Exam Delete Successfully"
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
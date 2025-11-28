using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Application.Utilities.Rules;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Lessons;

public class DeleteLessonHandler(
    ILogger<DeleteLessonHandler> logger,
    IUnitOfWork unitOfWork,
    LessonRule lessonRule)
    : IRequestHandler<DeleteLessonRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(DeleteLessonRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckEmptyModel)
            return new Response<BaseResponse>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Empty Request Model"]
            };

        try
        {
            var result = await lessonRule.LessonMustBeExist(request.Id, true);
            if (!result.Success)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Lesson Cannot be Found"]
                };

            unitOfWork.LessonRepository.Remove(result.Entity);
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Lesson Cannot be Deleted"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.OK,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Lesson Delete Successfully"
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
using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Application.Utilities.Rules;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Constants.Databases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Lessons;

public class UpdateLessonHandler(
    ILogger<UpdateLessonHandler> logger,
    IUnitOfWork unitOfWork,
    LessonRule lessonRule)
    : IRequestHandler<UpdateLessonRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(UpdateLessonRequest request, CancellationToken cancellationToken)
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
            
            unitOfWork.LessonRepository.Update(request.ToLesson(result.Entity));
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Lesson Cannot be Update"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.OK,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Lesson Update Successfully"
                }
            };
        }
        catch (DbUpdateException ex) when
            (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627) &&
             sqlEx.Message.Contains(UniqueKeyNames.LessonCode))
        {
            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Lesson Code Must Be Unique"]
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
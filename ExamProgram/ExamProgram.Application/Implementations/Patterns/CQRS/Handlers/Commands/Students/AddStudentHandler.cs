using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Constants.Databases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Students;

public class AddStudentHandler(
    ILogger<AddStudentHandler> logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddStudentRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(AddStudentRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckEmptyModel)
            return new Response<BaseResponse>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Empty Request Model"]
            };

        try
        {
            await unitOfWork.StudentRepository.AddAsync(request.ToStudent());
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Student Cannot be Created"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.Created,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Student Added Successfully"
                }
            };
        }
        catch (DbUpdateException ex) when
            (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627) &&
             sqlEx.Message.Contains(UniqueKeyNames.StudentNumber))
        {
            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Student Number Must Be Unique"]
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
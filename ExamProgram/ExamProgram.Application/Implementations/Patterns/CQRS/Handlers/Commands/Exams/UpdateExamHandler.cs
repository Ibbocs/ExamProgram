using System.Net;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.Rules;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Handlers.Commands.Exams;

public class UpdateExamHandler(
    ILogger<AddExamHandler> logger,
    IUnitOfWork unitOfWork,
    ExamRule examRule)
    : IRequestHandler<UpdateExamRequest, Response<BaseResponse>>
{
    public async Task<Response<BaseResponse>> Handle(UpdateExamRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckEmptyModel)
            return new Response<BaseResponse>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = ["Empty Request Model"]
            };

        try
        {
            var lesson = (await unitOfWork.LessonRepository.GetAsync(x => x.LessonCode == request.LessonCode))
                .SingleOrDefault();

            if (lesson == null || lesson.Id == -1)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Lesson Cannot be Found"]
                };

            var student = (await unitOfWork.StudentRepository
                .GetAsync(x => x.StudentNumber == request.StudentNumber)).SingleOrDefault();

            if (student == null || student.Id == -1)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Student Cannot be Found"]
                };

            if (student.GradeLevel != lesson.GradeLevel)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Grade level mismatch between student and lesson"]
                };

            var result = await examRule.ExamMustBeExist(request.Id, true);
            if (!result.Success)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Errors = ["Exam Cannot be Found"]
                };

            unitOfWork.ExamRepository.Update(request.ToExam(result.Entity, lesson.Id, student.Id));
            var rowAffected = await unitOfWork.CommitAsync();
            if (rowAffected == 0)
                return new Response<BaseResponse>()
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Errors = ["Exam Cannot be Updated"]
                };

            return new Response<BaseResponse>()
            {
                StatusCode = (int)HttpStatusCode.Created,
                Data = new BaseResponse()
                {
                    IsSuccess = true,
                    Message = "Exam Update Successfully"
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
using System.Net;
using ExamProgram.Domain.Models.Bases;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Validators;

public static class CustomValidatorResponse
{
    public static void UseCustomValidatorResponse(this IServiceCollection service)
    {
        service.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState.Values.Where(x => x.Errors.Count > 0)
                    .SelectMany(x => x.Errors).Select(x => x.ErrorMessage);

                var response = new Response<NoContentResult>()
                {
                    StatusCode = HttpStatusCode.BadRequest.GetHashCode(),
                    Errors = errors.ToList(),
                };
                return new BadRequestObjectResult(response);
            };
        });
    }
}
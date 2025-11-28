using System.Net.Mime;
using ExamProgram.Domain.Models.Bases;
using Microsoft.AspNetCore.Mvc;

namespace ExamProgram.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            _logger.LogError(ex.Message, ex.InnerException);

            httpContext.Response.ContentType = MediaTypeNames.Application.Json;
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var response = new Response<NoContentResult>
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Errors = ["Unexpected error occurred in global-exception handler", ex.Message]
            };

            await httpContext.Response.WriteAsJsonAsync(response);
        }
    }
}
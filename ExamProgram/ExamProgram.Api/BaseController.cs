using ExamProgram.Domain.Models.Bases;
using Microsoft.AspNetCore.Mvc;

namespace ExamProgram.Api;

[ApiController]
public class BaseController : ControllerBase
{
    [NonAction]
    protected IActionResult CreateActionResult<T>(Response<T> response)
    {
        if (response.StatusCode == 204)
        {
            return new ObjectResult(null)
            {
                StatusCode = response.StatusCode
            };
        }

        return new ObjectResult(response)
        {
            StatusCode = response.StatusCode
        };
    }
}
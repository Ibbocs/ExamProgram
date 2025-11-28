using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Students;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamProgram.Api.Controllers.V1;

[Route("api/v1/students")]
public class StudentsController(IMediator mediator) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> AddStudent(
        [FromBody] AddStudentRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpPut]
    public async Task<IActionResult> UpdateStudent(
        [FromBody] UpdateStudentRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePermission(int id)
        => CreateActionResult(await mediator.Send(new DeleteStudentRequest { Id = id }));

    [HttpGet("filter")]
    public async Task<IActionResult> FilterPermission([FromQuery] StudentFilterRequest request)
        => CreateActionResult(await mediator.Send(request));
}
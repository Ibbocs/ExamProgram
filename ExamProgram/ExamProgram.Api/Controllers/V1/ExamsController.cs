using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Exams;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamProgram.Api.Controllers.V1;

[Route("api/v1/exams")]
public class ExamsController(IMediator mediator) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> AddExam(
        [FromBody] AddExamRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpPut]
    public async Task<IActionResult> UpdateExam(
        [FromBody] UpdateExamRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePermission(int id)
        => CreateActionResult(await mediator.Send(new DeleteExamRequest { Id = id }));

    [HttpGet("filter")]
    public async Task<IActionResult> FilterPermission([FromQuery] ExamFilterRequest request)
        => CreateActionResult(await mediator.Send(request));
}
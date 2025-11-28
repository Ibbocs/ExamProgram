using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Lessons;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamProgram.Api.Controllers.V1;

[Route("api/v1/lessons")]
public class LessonsController(IMediator mediator) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> AddLesson(
        [FromBody] AddLessonRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpPut]
    public async Task<IActionResult> UpdateLesson(
        [FromBody] UpdateLessonRequest request) => CreateActionResult(await mediator.Send(request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePermission(int id)
        => CreateActionResult(await mediator.Send(new DeleteLessonRequest { Id = id }));

    [HttpGet("filter")]
    public async Task<IActionResult> FilterPermission([FromQuery] LessonFilterRequest request)
        => CreateActionResult(await mediator.Send(request));
}
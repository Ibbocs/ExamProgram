using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;

public class DeleteLessonRequest(int id) : IRequest<Response<BaseResponse>>
{
    public DeleteLessonRequest() : this(-1)
    {
    }

    public int Id { get; set; } = id;

    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel => Id == -1;
}
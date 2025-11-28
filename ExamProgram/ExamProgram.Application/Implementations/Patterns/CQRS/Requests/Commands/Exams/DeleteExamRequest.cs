using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;

public class DeleteExamRequest(int id) : IRequest<Response<BaseResponse>>
{
    public DeleteExamRequest() : this(-1)
    {
    }

    public int Id { get; set; } = id;

    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel => Id == -1;
}
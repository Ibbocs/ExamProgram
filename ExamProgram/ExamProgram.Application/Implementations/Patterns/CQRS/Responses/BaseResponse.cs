namespace ExamProgram.Application.Implementations.Patterns.CQRS.Responses;

public class BaseResponse(bool isSuccess, string message)
{
    public BaseResponse() : this(false, string.Empty)
    {
    }

    public bool IsSuccess { get; set; } = isSuccess;
    public string Message { get; set; } = message;
}
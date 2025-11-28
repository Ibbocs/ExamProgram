using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Students;

public class DeleteStudentRequestValidator : AbstractValidator<DeleteStudentRequest>
{
    public DeleteStudentRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
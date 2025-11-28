using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Exams;

public class DeleteExamRequestValidator : AbstractValidator<DeleteExamRequest>
{
    public DeleteExamRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
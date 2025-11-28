using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Lessons;

public class DeleteLessonRequestValidator : AbstractValidator<DeleteLessonRequest>
{
    public DeleteLessonRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Students;

public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("FirstName is required.")
            .MaximumLength(30).WithMessage("FirstName cannot exceed 30 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("LastName is required.")
            .MaximumLength(30).WithMessage("LastName cannot exceed 30 characters.");

        RuleFor(x => x.GradeLevel)
            .NotNull().WithMessage("Grade Level is required.")
            .InclusiveBetween(1, 11).WithMessage("Grade Level must be between 1 and 11.");

        RuleFor(x => x.StudentNumber)
            .NotNull().WithMessage("StudentNumber is required.");
    }
}
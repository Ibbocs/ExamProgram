using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Lessons;

public class UpdateLessonRequestValidator : AbstractValidator<UpdateLessonRequest>
{
    public UpdateLessonRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");

        RuleFor(x => x.LessonCode)
            .NotEmpty().WithMessage("Lesson Code is required.")
            .Length(3).WithMessage("Lesson Code must be exactly 3 characters long.");

        RuleFor(x => x.LessonName)
            .NotEmpty().WithMessage("Lesson Name is required.")
            .MaximumLength(30).WithMessage("Lesson Name cannot exceed 30 characters.");

        RuleFor(x => x.GradeLevel)
            .NotNull().WithMessage("Grade Level is required.")
            .InclusiveBetween(1, 11).WithMessage("Grade Level must be between 1 and 11.");

        RuleFor(x => x.TeacherFirstName)
            .NotEmpty().WithMessage("Teacher First Name is required.")
            .MaximumLength(20).WithMessage("Teacher First Name cannot exceed 20 characters.");

        RuleFor(x => x.TeacherLastName)
            .NotEmpty().WithMessage("Teacher Last Name is required.")
            .MaximumLength(20).WithMessage("Teacher Last Name cannot exceed 20 characters.");
    }
}
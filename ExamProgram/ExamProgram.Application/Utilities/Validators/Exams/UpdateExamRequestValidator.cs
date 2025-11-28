using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Exams;

public class UpdateExamRequestValidator : AbstractValidator<UpdateExamRequest>
{
    public UpdateExamRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().WithMessage("Id is required.");

        RuleFor(x => x.StudentNumber)
            .NotNull().WithMessage("StudentNumber is required.");

        RuleFor(x => x.LessonCode)
            .NotEmpty().WithMessage("Lesson Code is required.")
            .Length(3).WithMessage("Lesson Code must be exactly 3 characters long.");

        RuleFor(x => x.ExamDate)
            .NotNull().WithMessage("ExamDate is required.");

        RuleFor(x => x.Score)
            .NotEmpty().WithMessage("Score is required.")
            .InclusiveBetween(0, 5).WithMessage("Score must be between 0 and 5.");
    }
}
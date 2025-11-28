using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Lessons;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Lessons;

public class LessonFilterRequestValidator : AbstractValidator<LessonFilterRequest>
{
    public LessonFilterRequestValidator()
    {
        When(x => x.Id is not null, () =>
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id cannot be empty.");
        });

        When(x => x.LessonName is not null, () =>
        {
            RuleFor(x => x.LessonName)
                .NotEmpty().WithMessage("LessonName cannot be empty.")
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("LessonName cannot contain only whitespace.");
        });

        When(x => x.GradeLevel is not null, () =>
        {
            RuleFor(x => x.GradeLevel)
                .NotEmpty().WithMessage("GradeLevel cannot be empty.");
        });

        When(x => x.TeacherFirstName is not null, () =>
        {
            RuleFor(x => x.TeacherFirstName)
                .NotEmpty().WithMessage("TeacherFirstName cannot be empty.")
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("TeacherFirstName cannot contain only whitespace.");
        });

        When(x => x.TeacherLastName is not null, () =>
        {
            RuleFor(x => x.TeacherLastName)
                .NotEmpty().WithMessage("TeacherLastName cannot be empty.")
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("TeacherLastName cannot contain only whitespace.");
        });


        RuleFor(x => x)
            .Must(x =>
                (x.PageNumber is null && x.PageSize is null) ||
                (x.PageNumber.HasValue && x.PageSize.HasValue))
            .WithMessage("PageNumber and PageSize must both be provided or both be null.");

        When(x => x.PageNumber.HasValue, () =>
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("PageNumber must be greater than 0.");
        });

        When(x => x.PageSize.HasValue, () =>
        {
            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                .WithMessage("PageSize must be greater than 0.");
        });

        RuleFor(x => x.FilterLogic)
            .IsInEnum()
            .WithMessage("FilterLogic must be a valid enum value.");
    }
}
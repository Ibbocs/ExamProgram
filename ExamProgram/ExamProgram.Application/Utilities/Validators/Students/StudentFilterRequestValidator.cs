using ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Queries.Students;
using FluentValidation;

namespace ExamProgram.Application.Utilities.Validators.Students;

public class StudentFilterRequestValidator : AbstractValidator<StudentFilterRequest>
{
    public StudentFilterRequestValidator()
    {
        When(x => x.Id is not null, () =>
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id cannot be empty.");
        });

        When(x => x.FirstName is not null, () =>
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("FirstName cannot be empty.")
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("FirstName cannot contain only whitespace.");
        });

        When(x => x.LastName is not null, () =>
        {
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("LastName cannot be empty.")
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("LastName cannot contain only whitespace.");
        });

        When(x => x.GradeLevel is not null, () =>
        {
            RuleFor(x => x.GradeLevel)
                .NotEmpty().WithMessage("GradeLevel cannot be empty.");
        });

        When(x => x.StudentNumber is not null, () =>
        {
            RuleFor(x => x.StudentNumber)
                .NotEmpty().WithMessage("StudentNumber cannot be empty.");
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
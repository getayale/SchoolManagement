using FluentValidation;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class CreateAcademicYearCommandValidator
    : AbstractValidator<CreateAcademicYearCommand>
{
    public CreateAcademicYearCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.StartDate)
            .NotEmpty();

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage(
                "End date must be after start date.");
    }
}
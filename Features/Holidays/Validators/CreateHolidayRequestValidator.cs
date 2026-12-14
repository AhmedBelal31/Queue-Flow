using FluentValidation;
using QueueFlow.Features.Holidays.DTOs;

namespace QueueFlow.Features.Holidays.Validators;

public sealed class CreateHolidayRequestValidator : AbstractValidator<CreateHolidayRequest>
{
    public CreateHolidayRequestValidator()
    {
        RuleFor(x => x.Date)
            .GreaterThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Holiday date cannot be in the past.");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(200);
    }
}

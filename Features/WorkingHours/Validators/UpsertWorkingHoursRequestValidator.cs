using FluentValidation;
using QueueFlow.Features.WorkingHours.DTOs;

namespace QueueFlow.Features.WorkingHours.Validators;

public sealed class UpsertWorkingHoursRequestValidator : AbstractValidator<UpsertWorkingHoursRequest>
{
    public UpsertWorkingHoursRequestValidator()
    {
        RuleFor(x => x.Days)
            .NotEmpty()
            .WithMessage("At least one day must be provided.")
            .Must(days => days.Select(d => d.DayOfWeek).Distinct().Count() == days.Count)
            .WithMessage("Duplicate days of the week are not allowed.");

        RuleForEach(x => x.Days).ChildRules(day =>
        {
            day.RuleFor(d => d.DayOfWeek)
                .IsInEnum();

            day.RuleFor(d => d.CloseTime)
                .GreaterThan(d => d.OpenTime)
                .When(d => !d.IsClosed)
                .WithMessage("CloseTime must be after OpenTime when the day is open.");
        });
    }
}

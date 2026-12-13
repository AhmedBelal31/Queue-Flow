namespace QueueFlow.Features.Providers.Data.Validators;
using FluentValidation;
using QueueFlow.Features.Providers.DTOs;


public sealed class UpdateProviderRequestValidator
    : AbstractValidator<UpdateProviderRequest>
{
    public UpdateProviderRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?[0-9]{7,15}$")
            .WithMessage("Phone number must contain 7 to 15 digits.");

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(300);
    }
}
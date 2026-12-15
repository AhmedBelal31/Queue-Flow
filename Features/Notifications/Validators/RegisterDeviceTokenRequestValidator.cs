using FluentValidation;
using QueueFlow.Features.Notifications.DTOs;

namespace QueueFlow.Features.Notifications.Validators;

public sealed class RegisterDeviceTokenRequestValidator : AbstractValidator<RegisterDeviceTokenRequest>
{
    private static readonly string[] AllowedPlatforms = ["Android", "iOS", "Web"];

    public RegisterDeviceTokenRequestValidator()
    {
        RuleFor(x => x.FcmToken)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Platform)
            .NotEmpty()
            .Must(p => AllowedPlatforms.Contains(p, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Platform must be Android, iOS, or Web.");
    }
}

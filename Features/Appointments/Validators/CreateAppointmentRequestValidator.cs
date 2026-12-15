using FluentValidation;
using QueueFlow.Features.Appointments.DTOs;

namespace QueueFlow.Features.Appointments.Validators;

public sealed class CreateAppointmentRequestValidator : AbstractValidator<CreateAppointmentRequest>
{
    public CreateAppointmentRequestValidator()
    {
        RuleFor(x => x.ServiceId)
            .NotEmpty();

        RuleFor(x => x.EmployeeId)
            .NotEmpty();

        RuleFor(x => x.AppointmentDate)
            .GreaterThan(_ => DateTime.UtcNow)
            .WithMessage("Appointment date must be in the future.");
    }
}

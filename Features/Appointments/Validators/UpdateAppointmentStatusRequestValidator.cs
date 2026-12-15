using FluentValidation;
using QueueFlow.Features.Appointments.DTOs;

namespace QueueFlow.Features.Appointments.Validators;

public sealed class UpdateAppointmentStatusRequestValidator : AbstractValidator<UpdateAppointmentStatusRequest>
{
    public UpdateAppointmentStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum();
    }
}

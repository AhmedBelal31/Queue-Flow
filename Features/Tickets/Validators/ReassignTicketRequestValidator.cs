using FluentValidation;
using QueueFlow.Features.Tickets.DTOs;

namespace QueueFlow.Features.Tickets.Validators;

public sealed class ReassignTicketRequestValidator : AbstractValidator<ReassignTicketRequest>
{
    public ReassignTicketRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty();
    }
}

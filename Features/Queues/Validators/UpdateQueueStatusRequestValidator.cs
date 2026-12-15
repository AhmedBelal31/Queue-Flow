using FluentValidation;
using QueueFlow.Features.Queues.DTOs;

namespace QueueFlow.Features.Queues.Validators;

public sealed class UpdateQueueStatusRequestValidator : AbstractValidator<UpdateQueueStatusRequest>
{
    public UpdateQueueStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum();
    }
}

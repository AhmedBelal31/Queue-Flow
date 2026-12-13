using FluentValidation;
using QueueFlow.Features.Employees.DTOs;

namespace QueueFlow.Features.Employees.Validators;

public sealed class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(150);

        RuleFor(x => x.JobTitle)
            .NotEmpty()
            .MaximumLength(100);
    }
}

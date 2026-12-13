using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CreateDispatchHold;

public sealed class CreateDispatchHoldValidator : AbstractValidator<CreateDispatchHoldCommand>
{
    public CreateDispatchHoldValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(DispatchHold.MaxReasonLength);
        RuleFor(x => x.Channel)
            .IsInEnum();
    }
}

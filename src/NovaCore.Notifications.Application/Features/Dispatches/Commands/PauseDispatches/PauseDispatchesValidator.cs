using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.PauseDispatches;

public sealed class PauseDispatchesValidator : AbstractValidator<PauseDispatchesCommand>
{
    public PauseDispatchesValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(DispatchHold.MaxReasonLength);
    }
}

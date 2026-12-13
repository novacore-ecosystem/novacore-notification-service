using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;

public sealed class CancelDispatchesValidator : AbstractValidator<CancelDispatchesCommand>
{
    public CancelDispatchesValidator()
    {
        RuleFor(x => x.Filter)
            .Must(NarrowsSomething)
            .WithMessage("Cancelling cannot be undone, so say which messages.");
    }

    private static bool NarrowsSomething(DispatchFilter filter)
        => filter.HasCriteria();
}

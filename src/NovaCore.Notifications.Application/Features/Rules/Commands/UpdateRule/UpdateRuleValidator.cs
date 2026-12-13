using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.UpdateRule;

public sealed class UpdateRuleValidator : AbstractValidator<UpdateRuleCommand>
{
    public UpdateRuleValidator()
    {
        RuleFor(x => x.EventType)
            .Must(RuleEvents.Contains)
            .WithMessage("Rules are not applied to this event.");
    }
}

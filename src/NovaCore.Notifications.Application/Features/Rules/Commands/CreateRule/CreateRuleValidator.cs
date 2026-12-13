using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;

public sealed class CreateRuleValidator : AbstractValidator<CreateRuleCommand>
{
    public CreateRuleValidator()
    {
        RuleFor(x => x.EventType)
            .Must(RuleEvents.Contains)
            .WithMessage("Rules are not applied to this event.");
    }
}

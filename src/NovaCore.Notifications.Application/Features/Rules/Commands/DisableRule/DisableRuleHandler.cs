using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.DisableRule;

public sealed class DisableRuleHandler(
    INotificationRuleWriteService ruleWriteService) : ICommandHandler<DisableRuleCommand>
{
    public async Task Handle(
        DisableRuleCommand request,
        CancellationToken ct = default)
    {
        await ruleWriteService.DisableAsync(request.Id, ct);
    }
}

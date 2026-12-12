using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.EnableRule;

public sealed class EnableRuleHandler(
    INotificationRuleWriteService ruleWriteService) : ICommandHandler<EnableRuleCommand>
{
    public async Task Handle(
        EnableRuleCommand request,
        CancellationToken ct = default)
    {
        await ruleWriteService.EnableAsync(request.Id, ct);
    }
}

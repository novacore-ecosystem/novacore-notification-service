using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.UpdateRule;

public sealed class UpdateRuleHandler(
    INotificationRuleWriteService ruleWriteService) : ICommandHandler<UpdateRuleCommand>
{
    public async Task Handle(
        UpdateRuleCommand request,
        CancellationToken ct = default)
    {
        var change = NotificationRule.Create(
            request.Name,
            request.Description,
            request.EventType,
            request.Targets);
        await ruleWriteService.UpdateDefinitionAsync(
            request.Id,
            change,
            ct);
    }
}

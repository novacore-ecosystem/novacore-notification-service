using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;

public sealed class CreateRuleHandler(
    INotificationRuleWriteService ruleWriteService) : ICommandHandler<CreateRuleCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateRuleCommand request,
        CancellationToken ct = default)
    {
        var rule = NotificationRule.Create(
            request.Name,
            request.Description,
            request.EventType,
            request.Targets);
        await ruleWriteService.AddAsync(rule, ct);

        return rule.Id;
    }
}

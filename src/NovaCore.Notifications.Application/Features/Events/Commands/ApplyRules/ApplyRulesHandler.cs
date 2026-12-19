using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Application.Common.Targets;

namespace NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;

public sealed class ApplyRulesHandler(
    INotificationRuleReadService ruleReadService,
    IRecipientReadService recipientReadService,
    ITargetDelivery targetDelivery) : ICommandHandler<ApplyRulesCommand>
{
    private static readonly string[] _userIdKeys =
    [
        "userId",
        "customerId",
        "accountId",
    ];

    public async Task Handle(
        ApplyRulesCommand request,
        CancellationToken ct = default)
    {
        var rules = await ruleReadService.FindByEventAsync(
            request.EventType,
            ct);
        if (rules.Count == 0) return;

        var userId = FindUserId(request.Variables);
        var recipient = userId is null
            ? null
            : await recipientReadService.FindAsync(userId.Value, ct);

        foreach (var rule in rules)
        {
            var delivery = new TargetedDelivery
            {
                Targets = rule.Targets,
                UserId = userId,
                Email = request.Variables.GetValueOrDefault("email") ?? recipient?.Email,
                Language = recipient?.Language,
                Variables = request.Variables,
                ReferenceType = "Rule",
                ReferenceId = rule.Id.ToString(),
                DedupPrefix = $"rule:{rule.Id}:{request.RequestId}",
            };
            await targetDelivery.DeliverAsync(delivery, ct);
        }
    }

    /// <summary>
    /// Finds the user an event is about
    /// </summary>
    /// <param name="variables">Event values</param>
    /// <returns>The user id, or null when the event names none</returns>
    private static Guid? FindUserId(
        IReadOnlyDictionary<string, string> variables)
        => _userIdKeys
            .Select(x => variables.GetValueOrDefault(x))
            .Where(x => Guid.TryParse(x, out _))
            .Select(x => (Guid?)Guid.Parse(x!))
            .FirstOrDefault();
}

using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.ListRuleEvents;

public sealed class ListRuleEventsHandler : IQueryHandler<ListRuleEventsQuery, RuleEvent[]>
{
    public Task<RuleEvent[]> Handle(
        ListRuleEventsQuery request,
        CancellationToken ct = default)
    {
        RuleEvent[] events = [.. RuleEvents.All];

        return Task.FromResult(events);
    }
}

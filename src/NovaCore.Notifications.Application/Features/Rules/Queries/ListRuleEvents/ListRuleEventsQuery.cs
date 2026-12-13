using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.ListRuleEvents;

public sealed record ListRuleEventsQuery : IQuery<RuleEvent[]>;

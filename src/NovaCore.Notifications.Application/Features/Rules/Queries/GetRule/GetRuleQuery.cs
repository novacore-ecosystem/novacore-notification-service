using NovaCore.Notifications.Application.Features.Rules.DTOs;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.GetRule;

public sealed record GetRuleQuery(Guid Id) : IQuery<RuleDto>;

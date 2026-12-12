using NovaCore.Notifications.Application.Features.Rules.DTOs;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.ListRules;

public sealed record ListRulesQuery(
    int Page,
    int PageSize) : IQuery<PaginatedResult<RuleDto>>;

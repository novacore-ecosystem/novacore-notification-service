using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Application.Features.Rules.DTOs;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.ListRules;

public sealed class ListRulesHandler(
    INotificationRuleReadService ruleReadService) : IQueryHandler<ListRulesQuery, PaginatedResult<RuleDto>>
{
    public async Task<PaginatedResult<RuleDto>> Handle(
        ListRulesQuery request,
        CancellationToken ct = default)
    {
        var page = await ruleReadService.ListAsync(
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(RuleDto.From)
            .ToList();

        return PaginatedResult<RuleDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}

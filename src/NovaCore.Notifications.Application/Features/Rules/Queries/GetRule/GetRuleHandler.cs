using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Application.Features.Rules.DTOs;
using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Queries.GetRule;

public sealed class GetRuleHandler(
    INotificationRuleReadService ruleReadService) : IQueryHandler<GetRuleQuery, RuleDto>
{
    public async Task<RuleDto> Handle(
        GetRuleQuery request,
        CancellationToken ct = default)
    {
        var rule = await ruleReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationRule), request.Id);

        return RuleDto.From(rule);
    }
}

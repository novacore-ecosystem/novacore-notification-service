using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.Commands.DeleteRule;

public sealed class DeleteRuleHandler(
    INotificationRuleWriteService ruleWriteService) : ICommandHandler<DeleteRuleCommand>
{
    public async Task Handle(
        DeleteRuleCommand request,
        CancellationToken ct = default)
    {
        await ruleWriteService.DeleteAsync(request.Id, ct);
    }
}

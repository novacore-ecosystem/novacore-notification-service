using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.Groups;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.UpdateCampaign;

public sealed class UpdateCampaignHandler(
    INotificationGroupReadService groupReadService,
    INotificationCampaignWriteService campaignWriteService) : ICommandHandler<UpdateCampaignCommand>
{
    public async Task Handle(
        UpdateCampaignCommand request,
        CancellationToken ct = default)
    {
        _ = await groupReadService.FindAsync(request.GroupId, ct)
            ?? throw new NotFoundException(nameof(NotificationGroup), request.GroupId);

        var schedule = CampaignSchedule.Create(
            request.ExecutionType,
            request.StartAt,
            request.EndAt,
            request.CronExpression);
        var change = NotificationCampaign.Create(
            request.Name,
            request.Description,
            request.GroupId,
            schedule,
            request.Targets);
        await campaignWriteService.UpdateDefinitionAsync(
            request.Id,
            change,
            ct);
    }
}

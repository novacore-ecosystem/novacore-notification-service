using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.Groups;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.CreateCampaign;

public sealed class CreateCampaignHandler(
    INotificationGroupReadService groupReadService,
    INotificationCampaignWriteService campaignWriteService) : ICommandHandler<CreateCampaignCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateCampaignCommand request,
        CancellationToken ct = default)
    {
        _ = await groupReadService.FindAsync(request.GroupId, ct)
            ?? throw new NotFoundException(nameof(NotificationGroup), request.GroupId);

        var schedule = CampaignSchedule.Create(
            request.ExecutionType,
            request.StartAt,
            request.EndAt,
            request.CronExpression);
        var campaign = NotificationCampaign.Create(
            request.Name,
            request.Description,
            request.GroupId,
            schedule,
            request.Targets);
        await campaignWriteService.AddAsync(campaign, ct);

        return campaign.Id;
    }
}

using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Persistence.Contexts.Campaigns.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Campaigns.Write;

public sealed class CampaignWriteService(
    ICampaignRepository repository,
    IUnitOfWork unitOfWork) : INotificationCampaignWriteService, IPersistenceService
{
    public async Task AddAsync(
        NotificationCampaign campaign,
        CancellationToken ct = default)
    {
        await repository.AddAsync(campaign, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDefinitionAsync(
        Guid id,
        NotificationCampaign change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            campaign => campaign.Update(
                change.Name,
                change.Description,
                change.GroupId,
                change.Schedule,
                change.Targets),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            campaign => campaign.Activate(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task PauseAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            campaign => campaign.Pause(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            campaign => campaign.Disable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RecordExecutionAsync(
        Guid id,
        DateTime executedAt,
        DateTime? nextAt,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            campaign => campaign.RecordExecution(executedAt, nextAt),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

namespace NovaCore.Notifications.Persistence.Contexts.Campaigns.Repositories;

public sealed class CampaignRepo(NotificationDbContext context)
    : NotificationBaseRepository<NotificationCampaign>(context), ICampaignRepository
{
}

using MediatR;

using NovaCore.BuildingBlock.BackgroundJobs.Jobs;
using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Features.Campaigns.Commands.RunCampaign;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Campaigns;

/// <summary>
/// Runs the due campaigns of the host and of every tenant once a minute
/// </summary>
public sealed class CampaignJob(
    ITenantRunner tenantRunner,
    TimeProvider timeProvider,
    IAppLogger<CampaignJob> logger) : IRecurringJob
{
    public string JobId => "notification-campaigns";
    public string CronExpression => "* * * * *";
    public bool IsInit => false;

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var tenantIds = await tenantRunner.ListAsync(cancellationToken);

        foreach (var tenantId in tenantIds)
        {
            try
            {
                await RunTenantAsync(tenantId, cancellationToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.Error(
                    error,
                    "Campaigns of tenant {TenantId} failed",
                    tenantId);
            }
        }
    }

    /// <summary>
    /// Runs the due campaigns of one tenant, each in its own scope
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    private async Task RunTenantAsync(
        Guid? tenantId,
        CancellationToken ct)
    {
        IReadOnlyList<Guid> dueIds = [];
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) =>
            {
                var reads = services.GetRequiredService<INotificationCampaignReadService>();
                dueIds = await reads.FindDueIdsAsync(
                    timeProvider.GetUtcNow().UtcDateTime,
                    token);
            },
            ct);

        foreach (var campaignId in dueIds)
        {
            var command = new RunCampaignCommand(campaignId);
            await tenantRunner.RunAsync(
                tenantId,
                (services, token) => services
                    .GetRequiredService<ISender>()
                    .Send(command, token),
                ct);
        }
    }
}

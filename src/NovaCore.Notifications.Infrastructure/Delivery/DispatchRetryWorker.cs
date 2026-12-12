using Microsoft.Extensions.Hosting;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Picks up failed and abandoned dispatches and tries them again.
/// </summary>
public sealed class DispatchRetryWorker(
    IDispatchStore dispatchStore,
    ITenantRunner tenantRunner,
    IOptions<DispatchSettings> options,
    TimeProvider timeProvider,
    IAppLogger<DispatchRetryWorker> logger) : BackgroundService
{
    /// <summary>
    /// Polls until the service stops.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.PollingInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.Error(error, "Looking for due dispatches failed");
            }
        }
    }

    /// <summary>
    /// Claims one batch and processes it.
    /// </summary>
    public async Task RunOnceAsync(CancellationToken ct = default)
    {
        var settings = options.Value;
        var dispatches = await dispatchStore.ClaimDueAsync(
            settings.BatchSize,
            settings.Lease,
            ct);

        foreach (var dispatch in dispatches)
            await ProcessAsync(dispatch, ct);
    }

    /// <summary>
    /// Processes one entry as its tenant; one entry never stops the batch.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    private async Task ProcessAsync(
        NotificationDispatch dispatch,
        CancellationToken ct)
    {
        try
        {
            await tenantRunner.RunAsync(
                dispatch.TenantId,
                (services, token) => services.GetRequiredService<IDispatchProcessor>().ProcessAsync(dispatch, token),
                ct);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            // Counted as an attempt, so an entry of a broken tenant still ends up dead-lettered
            dispatch.MarkFailed(
                error.Message,
                timeProvider.GetUtcNow().UtcDateTime,
                options.Value.ToRetryPolicy(),
                options.Value.DeadRetention);
            await dispatchStore.UpdateAsync(dispatch, ct);
            logger.Error(error, "Dispatch {DispatchId} could not be processed", dispatch.Id);
        }
    }
}

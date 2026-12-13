using Microsoft.Extensions.Hosting;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Picks up failed and abandoned dispatches and tries them again.
/// </summary>
public sealed class DispatchRetryWorker(
    IDispatchStore dispatchStore,
    IDispatchExecutor executor,
    IOptions<DispatchSettings> options,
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
            await executor.ExecuteAsync(dispatch, ct);
    }
}

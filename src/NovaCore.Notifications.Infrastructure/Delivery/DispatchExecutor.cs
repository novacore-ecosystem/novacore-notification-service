using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Runs a claimed dispatch inside its tenant and records a failure to even get there
/// </summary>
public sealed class DispatchExecutor(
    IDispatchStore dispatchStore,
    ITenantRunner tenantRunner,
    IOptions<DispatchSettings> options,
    TimeProvider timeProvider,
    IAppLogger<DispatchExecutor> logger) : IDispatchExecutor
{
    public async Task ExecuteAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        await RunAsync(
            dispatch,
            (processor, token) => processor.ProcessAsync(dispatch, token),
            ct);
    }

    public async Task ForceAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        await RunAsync(
            dispatch,
            (processor, token) => processor.ForceAsync(dispatch, token),
            ct);
    }

    /// <summary>
    /// Processes one entry as its tenant; it never throws for the entry's own trouble
    /// </summary>
    /// <param name="dispatch">Entry</param>
    /// <param name="attempt">What to do with the processor of that tenant</param>
    private async Task RunAsync(
        NotificationDispatch dispatch,
        Func<IDispatchProcessor, CancellationToken, Task> attempt,
        CancellationToken ct)
    {
        try
        {
            await tenantRunner.RunAsync(
                dispatch.TenantId,
                (services, token) => attempt(
                    services.GetRequiredService<IDispatchProcessor>(),
                    token),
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
            logger.Error(
                error,
                "Dispatch {DispatchId} could not be processed",
                dispatch.Id);
        }
    }
}

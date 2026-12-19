using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.ValueObjects;

namespace NovaCore.Notifications.Application.Common.Delivery;

/// <summary>
/// Journals before sending, so a message survives a failure or a stopped process
/// </summary>
public sealed class NotificationDispatcher(
    IDispatchStore dispatchStore,
    IDispatchProcessor processor,
    ITenantContext tenantContext,
    IOptions<DispatchSettings> options,
    TimeProvider timeProvider,
    IAppLogger<NotificationDispatcher> logger) : INotificationDispatcher
{
    public async Task DispatchAsync(
        DispatchRequest request,
        CancellationToken ct = default)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var message = ToMessage(request);
        var dispatch = NotificationDispatch.Create(
            message,
            now,
            settings.Lease);
        var isOverLimit = await IsOverLimitAsync(
            request,
            now,
            ct);
        if (isOverLimit)
            dispatch.Reject(
                "Recipient limit reached.",
                now,
                settings.DeadRetention);

        var isNew = await dispatchStore.TryAddAsync(dispatch, ct);
        if (!isNew)
        {
            logger.Information(
                "Skipped repeated dispatch {DedupKey}",
                request.DedupKey);
            return;
        }

        if (isOverLimit)
        {
            logger.Warning(
                "Rejected dispatch {DispatchId}: recipient limit reached",
                dispatch.Id);
            return;
        }

        await processor.ProcessAsync(dispatch, ct);
    }

    /// <summary>
    /// Whether the recipient already got as many messages as the window allows
    /// </summary>
    /// <param name="request">Request</param>
    /// <param name="now">Current time</param>
    /// <returns>True when over the limit</returns>
    private async Task<bool> IsOverLimitAsync(
        DispatchRequest request,
        DateTime now,
        CancellationToken ct)
    {
        var settings = options.Value;
        if (!request.IsRateLimited || settings.MaxPerRecipient <= 0) return false;

        var count = await dispatchStore.CountRecentAsync(
            tenantContext.TenantId,
            request.Recipient,
            request.Channel,
            now - settings.RateLimitWindow,
            ct);

        return count >= settings.MaxPerRecipient;
    }

    /// <summary>
    /// Builds the journal content of a request for the current tenant
    /// </summary>
    /// <param name="request">Request</param>
    /// <returns>The message</returns>
    private DispatchMessage ToMessage(DispatchRequest request)
        => new()
        {
            TenantId = tenantContext.TenantId,
            AppId = request.AppId,
            Channel = request.Channel,
            Recipient = request.Recipient,
            Subject = request.Subject,
            Body = request.Body,
            ReferenceType = request.ReferenceType,
            ReferenceId = request.ReferenceId,
            DedupKey = request.DedupKey,
            IsSensitive = request.IsSensitive,
        };
}

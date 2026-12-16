using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Domain.Dispatches.Enums;
using NovaCore.Notifications.Domain.Dispatches.Policies;

namespace NovaCore.Notifications.Domain.Dispatches;

/// <summary>
/// Journal entry of one message to deliver, kept until it is safely sent
/// </summary>
public sealed class NotificationDispatch : Document<Guid>
{
    /// <summary>Tenant whose channel settings apply</summary>
    public Guid? TenantId { get; private set; }
    /// <summary>App whose channel settings apply</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Channel to send through</summary>
    public ChannelType Channel { get; private set; }
    /// <summary>Address or user id to reach</summary>
    public string Recipient { get; private set; } = string.Empty;
    /// <summary>Subject or title</summary>
    public string Subject { get; private set; } = string.Empty;
    /// <summary>Rendered body</summary>
    public string Body { get; private set; } = string.Empty;
    /// <summary>What caused the message</summary>
    public string ReferenceType { get; private set; } = string.Empty;
    /// <summary>Id of what caused the message</summary>
    public string ReferenceId { get; private set; } = string.Empty;
    /// <summary>Key that makes a repeated request a no-op</summary>
    public string? DedupKey { get; private set; }
    /// <summary>Whether the body must not be kept after sending</summary>
    public bool IsSensitive { get; private set; }
    /// <summary>Delivery state</summary>
    public DispatchStatus Status { get; private set; }
    /// <summary>Attempts that failed</summary>
    public int Attempts { get; private set; }
    /// <summary>Moment the next attempt is allowed</summary>
    public DateTime? NextAttemptAt { get; private set; }
    /// <summary>Moment an unfinished attempt is given up on</summary>
    public DateTime? LockedUntil { get; private set; }
    /// <summary>Last failure</summary>
    public string? LastError { get; private set; }
    /// <summary>Why it is paused</summary>
    public string? PauseReason { get; private set; }
    /// <summary>Delivery moment</summary>
    public DateTime? SentAt { get; private set; }
    /// <summary>Moment the entry may be deleted</summary>
    public DateTime? ExpiresAt { get; private set; }
    /// <summary>Statuses waiting in the queue, which can be paused</summary>
    public static IReadOnlyList<DispatchStatus> Pausable { get; } =
    [
        DispatchStatus.Pending,
        DispatchStatus.Failed,
    ];
    /// <summary>Statuses an operator can discard</summary>
    public static IReadOnlyList<DispatchStatus> Cancellable { get; } =
    [
        DispatchStatus.Pending,
        DispatchStatus.Failed,
        DispatchStatus.Paused,
        DispatchStatus.DeadLettered,
    ];
    /// <summary>Statuses an operator can send at once</summary>
    public static IReadOnlyList<DispatchStatus> SendableNow { get; } =
    [
        DispatchStatus.Pending,
        DispatchStatus.Failed,
        DispatchStatus.Paused,
        DispatchStatus.DeadLettered,
    ];

    private NotificationDispatch()
    {
    }

    #region Creation

    // A new entry starts claimed by whoever creates it, so it can be sent at once

    /// <summary>
    /// Creates an entry that is being sent by the caller
    /// </summary>
    /// <param name="message">What to send</param>
    /// <param name="now">Current time in UTC</param>
    /// <param name="lease">Time the caller has to finish</param>
    /// <returns>The entry</returns>
    public static NotificationDispatch Create(
        DispatchMessage message,
        DateTime now,
        TimeSpan lease)
    {
        if (message.Channel == ChannelType.InApp)
            throw ExceptionFactory.InvalidState("The notification center is written directly.");

        if (string.IsNullOrWhiteSpace(message.Recipient))
            throw ExceptionFactory.RequiredField("A dispatch needs a recipient.");

        if (string.IsNullOrWhiteSpace(message.Body))
            throw ExceptionFactory.RequiredField("A dispatch needs a body.");

        return new NotificationDispatch
        {
            Id = Guid.CreateVersion7(),
            TenantId = message.TenantId,
            AppId = message.AppId,
            Channel = message.Channel,
            Recipient = message.Recipient.Trim(),
            Subject = message.Subject,
            Body = message.Body,
            ReferenceType = message.ReferenceType,
            ReferenceId = message.ReferenceId,
            DedupKey = message.DedupKey,
            IsSensitive = message.IsSensitive,
            Status = DispatchStatus.Processing,
            CreatedAt = now,
            UpdatedAt = now,
            LockedUntil = now + lease,
        };
    }

    #endregion

    #region Delivery

    // Outcomes of an attempt and manual recovery

    /// <summary>
    /// Records a delivery and drops a sensitive body
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    /// <param name="retention">How long the entry is kept</param>
    public void MarkSent(
        DateTime now,
        TimeSpan retention)
    {
        Status = DispatchStatus.Sent;
        SentAt = now;
        ExpiresAt = now + retention;
        NextAttemptAt = null;
        LockedUntil = null;
        LastError = null;
        DropSensitiveBody();
    }

    /// <summary>
    /// Records a failed attempt and schedules the next one, or gives up
    /// </summary>
    /// <param name="error">Failure</param>
    /// <param name="now">Current time in UTC</param>
    /// <param name="policy">Retry policy</param>
    /// <param name="deadRetention">How long a given up entry is kept</param>
    public void MarkFailed(
        string error,
        DateTime now,
        DispatchRetryPolicy policy,
        TimeSpan deadRetention)
    {
        Attempts++;
        LastError = error;
        LockedUntil = null;

        var delay = policy.DelayAfter(Attempts);
        Status = delay is null
            ? DispatchStatus.DeadLettered
            : DispatchStatus.Failed;
        NextAttemptAt = now + delay;
        ExpiresAt = delay is null
            ? now + deadRetention
            : null;
    }

    /// <summary>
    /// Refuses the message without trying to send it
    /// </summary>
    /// <param name="reason">Reason</param>
    /// <param name="now">Current time in UTC</param>
    /// <param name="retention">How long the entry is kept</param>
    public void Reject(
        string reason,
        DateTime now,
        TimeSpan retention)
    {
        Status = DispatchStatus.Rejected;
        LastError = reason;
        LockedUntil = null;
        ExpiresAt = now + retention;
        DropSensitiveBody();
    }

    /// <summary>
    /// Holds the entry back instead of sending it
    /// </summary>
    /// <param name="reason">Reason</param>
    public void Pause(string reason)
    {
        Status = DispatchStatus.Paused;
        PauseReason = reason;
        NextAttemptAt = null;
        LockedUntil = null;
        ExpiresAt = null;
    }

    /// <summary>
    /// Puts a given up entry back in the queue
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    public void Requeue(DateTime now)
    {
        if (Status != DispatchStatus.DeadLettered)
            throw ExceptionFactory.InvalidStatus($"Cannot retry a dispatch in {Status} status.");

        Status = DispatchStatus.Failed;
        Attempts = 0;
        NextAttemptAt = now;
        ExpiresAt = null;
    }

    /// <summary>
    /// Removes a body that must not be kept
    /// </summary>
    private void DropSensitiveBody()
    {
        if (IsSensitive)
            Body = string.Empty;
    }

    #endregion
}

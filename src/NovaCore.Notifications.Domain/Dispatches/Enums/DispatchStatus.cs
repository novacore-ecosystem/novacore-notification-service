namespace NovaCore.Notifications.Domain.Dispatches.Enums;

/// <summary>
/// State of a delivery request.
/// </summary>
public enum DispatchStatus
{
    /// <summary>Waiting to be sent.</summary>
    Pending = 1,
    /// <summary>Being sent.</summary>
    Processing = 2,
    /// <summary>Delivered to the provider.</summary>
    Sent = 3,
    /// <summary>Waiting for a retry.</summary>
    Failed = 4,
    /// <summary>Gave up.</summary>
    DeadLettered = 5,
    /// <summary>Refused before sending.</summary>
    Rejected = 6,
    /// <summary>Held back until someone resumes it.</summary>
    Paused = 7,
    /// <summary>Discarded by an operator.</summary>
    Cancelled = 8,
}

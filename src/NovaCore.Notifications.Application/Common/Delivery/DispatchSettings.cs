using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Policies;

namespace NovaCore.Notifications.Application.Common.Delivery;

/// <summary>
/// Delivery, retry, retention and rate limit settings.
/// </summary>
public sealed class DispatchSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Dispatch";

    /// <summary>How often due retries are looked for.</summary>
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(2);
    /// <summary>Retries taken per poll.</summary>
    public int BatchSize { get; set; } = 50;
    /// <summary>Time an attempt may take before another instance retries it.</summary>
    public TimeSpan Lease { get; set; } = TimeSpan.FromMinutes(2);
    /// <summary>Delay unit of the retries; it doubles with every failure.</summary>
    public TimeSpan BaseDelay { get; set; } = TimeSpan.FromSeconds(1);
    /// <summary>Attempts before an entry is dead-lettered.</summary>
    public int MaxAttempts { get; set; } = 8;
    /// <summary>Longest delay between retries.</summary>
    public TimeSpan MaximumDelay { get; set; } = TimeSpan.FromMinutes(5);
    /// <summary>How long a delivered entry is kept.</summary>
    public TimeSpan SentRetention { get; set; } = TimeSpan.FromDays(1);
    /// <summary>How long a given up entry is kept.</summary>
    public TimeSpan DeadRetention { get; set; } = TimeSpan.FromDays(30);
    /// <summary>Messages one recipient may get per window on a channel; zero turns the limit off.</summary>
    public int MaxPerRecipient { get; set; } = 10;
    /// <summary>Window of the recipient limit.</summary>
    public TimeSpan RateLimitWindow { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    /// Gets the retry policy these settings describe.
    /// </summary>
    /// <returns>The policy</returns>
    public DispatchRetryPolicy ToRetryPolicy()
        => new(
            BaseDelay,
            MaxAttempts,
            MaximumDelay);
}

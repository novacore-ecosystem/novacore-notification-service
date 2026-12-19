namespace NovaCore.Notifications.Domain.Dispatches.ValueObjects;

/// <summary>
/// Delays between delivery attempts, doubling until the attempts run out
/// </summary>
/// <param name="BaseDelay">Delay unit</param>
/// <param name="MaxAttempts">Attempts before giving up</param>
/// <param name="MaximumDelay">Longest delay</param>
public sealed record DispatchRetryPolicy(
    TimeSpan BaseDelay,
    int MaxAttempts,
    TimeSpan MaximumDelay)
{
    /// <summary>
    /// Computes the delay after a failed attempt
    /// </summary>
    /// <param name="attempts">Attempts so far</param>
    /// <returns>The delay, or null when no attempt is left</returns>
    public TimeSpan? DelayAfter(int attempts)
    {
        if (attempts >= MaxAttempts) return null;

        var delayMs = BaseDelay.TotalMilliseconds * Math.Pow(2, attempts);

        return delayMs > MaximumDelay.TotalMilliseconds
            ? MaximumDelay
            : TimeSpan.FromMilliseconds(delayMs);
    }
}

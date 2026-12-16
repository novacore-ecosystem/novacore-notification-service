using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Domain.Dispatches.Enums;
using NovaCore.Notifications.Domain.Dispatches.Policies;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.UnitTests.Domain.Dispatches;

public sealed class NotificationDispatchTests
{
    private static readonly DateTime _now = new(
        2026,
        1,
        1,
        0,
        0,
        0,
        DateTimeKind.Utc);
    private static readonly DispatchRetryPolicy _policy = new(
        TimeSpan.FromSeconds(1),
        8,
        TimeSpan.FromMinutes(5));

    [Fact]
    public void RetryDelays_DoubleAndStayWithinFiveMinutes()
    {
        var delays = Enumerable
            .Range(1, 7)
            .Select(x => _policy.DelayAfter(x)!.Value.TotalSeconds)
            .ToArray();

        delays.ShouldBe([2, 4, 8, 16, 32, 64, 128]);
        delays.Sum().ShouldBeLessThanOrEqualTo(300);
        _policy.DelayAfter(8).ShouldBeNull();
    }

    [Fact]
    public void MarkFailed_LastAttempt_DeadLetters()
    {
        var dispatch = Create();

        for (var i = 0; i < _policy.MaxAttempts; i++)
            dispatch.MarkFailed(
                "boom",
                _now,
                _policy,
                TimeSpan.FromDays(30));

        dispatch.Status.ShouldBe(DispatchStatus.DeadLettered);
        dispatch.NextAttemptAt.ShouldBeNull();
        dispatch.ExpiresAt.ShouldBe(_now.AddDays(30));
    }

    [Fact]
    public void MarkSent_SensitiveBody_IsDropped()
    {
        var dispatch = Create();

        dispatch.MarkSent(_now, TimeSpan.FromDays(1));

        dispatch.Body.ShouldBeEmpty();
        dispatch.ExpiresAt.ShouldBe(_now.AddDays(1));
    }

    private static NotificationDispatch Create()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Email,
            Recipient = "a@nova.dev",
            Subject = "Code",
            Body = "123456",
            ReferenceType = "Test",
            ReferenceId = "1",
            IsSensitive = true,
        };

        return NotificationDispatch.Create(
            message,
            _now,
            TimeSpan.FromMinutes(1));
    }
}

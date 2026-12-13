using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.UnitTests.Domain.Dispatches;

public sealed class DispatchHoldTests
{
    private static readonly Guid _tenantId = Guid.CreateVersion7();
    private static readonly Guid _appId = Guid.CreateVersion7();

    [Fact]
    public void Matches_HoldWithoutCriteria_CoversEverything()
    {
        var hold = Hold();

        hold.Matches(Dispatch()).ShouldBeTrue();
    }

    [Fact]
    public void Matches_EveryCriterionEqual_Covers()
    {
        var hold = Hold(
            _tenantId,
            _appId,
            ChannelType.Email,
            "Order");

        hold.Matches(Dispatch()).ShouldBeTrue();
    }

    [Fact]
    public void Matches_AnotherApp_DoesNotCover()
    {
        var hold = Hold(appId: Guid.CreateVersion7());

        hold.Matches(Dispatch()).ShouldBeFalse();
    }

    [Fact]
    public void Pause_TakesTheEntryOutOfTheQueue()
    {
        var dispatch = Dispatch();

        dispatch.Pause("flood");

        dispatch.Status.ShouldBe(DispatchStatus.Paused);
        dispatch.PauseReason.ShouldBe("flood");
        dispatch.LockedUntil.ShouldBeNull();
        dispatch.ExpiresAt.ShouldBeNull();
    }

    private static DispatchHold Hold(
        Guid? tenantId = null,
        Guid? appId = null,
        ChannelType? channel = null,
        string? referenceType = null)
        => DispatchHold.Create(
            tenantId,
            appId,
            channel,
            referenceType,
            "flood",
            DateTime.UtcNow);

    private static NotificationDispatch Dispatch()
    {
        var message = new DispatchMessage
        {
            TenantId = _tenantId,
            AppId = _appId,
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "order",
            ReferenceId = "1",
        };

        return NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }
}

using NovaCore.BuildingBlock.Domain.Attributes;
using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.UnitTests.Domain;

public sealed class AuditedContentTests
{
    [Theory]
    [InlineData(nameof(UserNotification.Body))]
    [InlineData(nameof(UserNotification.Metadata))]
    public void DeliveredContent_IsKeptOutOfTheAuditTrail(string property)
    {
        var declared = typeof(UserNotification).GetProperty(property)!;

        Assert.True(
            declared.IsDefined(typeof(AuditIgnoreAttribute), inherit: true));
    }
}

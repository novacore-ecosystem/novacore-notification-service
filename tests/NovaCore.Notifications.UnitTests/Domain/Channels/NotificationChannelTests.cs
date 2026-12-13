using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.UnitTests.Domain.Channels;

public sealed class NotificationChannelTests
{
    [Fact]
    public void Create_InApp_Throws()
    {
        var settings = new Dictionary<string, string>();

        Should.Throw<InvalidStateException>(() => NotificationChannel.Create(
            ChannelType.InApp,
            null,
            "Center",
            settings));
    }
}

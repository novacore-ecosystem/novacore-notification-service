using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.Definitions;
using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.UnitTests.Domain.UserNotifications;

public sealed class UserNotificationTests
{
    [Fact]
    public void MarkRead_ArchivedEntry_StaysArchived()
    {
        var content = new UserNotificationContent
        {
            Category = "Account",
            Type = "Welcome",
            Title = "Hi",
            Body = "Hello",
        };
        var notification = UserNotification.Create(Guid.NewGuid(), content);
        notification.Archive();

        notification.MarkRead(DateTime.UtcNow);

        notification.Status.ShouldBe(NotificationStatus.Archived);
        notification.ReadAt.ShouldBeNull();
    }
}

using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.UnitTests.Domain.Groups;

public sealed class NotificationGroupTests
{
    [Fact]
    public void Create_KeepsOnlyWhatTheAudienceTypeUses()
    {
        var group = NotificationGroup.Create(
            "Admins",
            null,
            AudienceType.Roles,
            [Guid.NewGuid()],
            ["admin", " admin ", ""]);

        group.UserIds.ShouldBeEmpty();
        group.Roles.ShouldBe(["admin"]);
    }

    [Fact]
    public void Create_ListedUsersWithoutUsers_Throws()
    {
        Should.Throw<EmptyCollectionException>(() => NotificationGroup.Create(
            "Some",
            null,
            AudienceType.SpecificUsers,
            [],
            null));
    }
}

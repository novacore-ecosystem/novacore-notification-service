using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.UnitTests.Domain.Recipients;

public sealed class RecipientTests
{
    [Fact]
    public void Update_WithoutNameAndRoles_KeepsThem()
    {
        var recipient = Recipient.Create(
            Guid.NewGuid(),
            "a@nova.dev",
            "Ann",
            ["admin"]);

        recipient.Update(
            "b@nova.dev",
            null,
            null);

        recipient.DisplayName.ShouldBe("Ann");
        recipient.Roles.ShouldBe(["admin"]);
    }
}

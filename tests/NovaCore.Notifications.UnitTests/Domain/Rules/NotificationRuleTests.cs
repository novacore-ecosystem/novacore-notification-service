using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.UnitTests.Domain.Rules;

public sealed class NotificationRuleTests
{
    [Fact]
    public void Create_BlankEventType_Throws()
    {
        var target = new NotificationTarget
        {
            Channel = ChannelType.InApp,
            TemplateId = Guid.NewGuid(),
        };

        Should.Throw<InvalidArgumentException>(() => NotificationRule.Create(
            "Rule",
            null,
            " ",
            [target]));
    }
}

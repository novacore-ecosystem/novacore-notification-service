namespace NovaCore.Notifications.UnitTests.Domain.ValueObjects;

public sealed class NotificationTargetTests
{
    [Fact]
    public void Validate_EmptyList_Throws()
    {
        Should.Throw<EmptyCollectionException>(() => NotificationTarget.Validate([]));
    }

    [Fact]
    public void Validate_SamePairTwice_Throws()
    {
        var target = new NotificationTarget
        {
            Channel = ChannelType.Email,
            TemplateId = Guid.NewGuid(),
        };

        Should.Throw<BusinessRuleException>(() => NotificationTarget.Validate([
            target,
            target,
        ]));
    }
}

using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Contract.Orders.Events;
using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.BuildingBlock.Contract.Users.Events;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.UnitTests.Domain.Templates.Catalogs;

public sealed class SystemTemplatesTests
{
    [Fact]
    public void All_EachEventAndCodeAppearsOnce()
    {
        var codes = SystemTemplates.All
            .Select(x => x.Code)
            .ToList();
        var events = SystemTemplates.All
            .Select(x => x.EventType)
            .ToList();

        codes.ShouldBeUnique();
        events.ShouldBeUnique();
    }

    [Fact]
    public void All_EventTypesNameRealEvents()
    {
        string[] published =
        [
            nameof(EmailVerificationCodeRequestedIntegrationEvent),
            nameof(EmailVerificationRequestedIntegrationEvent),
            nameof(PasswordResetRequestedIntegrationEvent),
            nameof(UserProfileCreatedIntegrationEvent),
            nameof(OrderConfirmedIntegrationEvent),
            nameof(OrderCancelledIntegrationEvent),
        ];
        var declared = SystemTemplates.All
            .Select(x => x.EventType)
            .ToList();

        declared.ShouldBe(published, ignoreOrder: true);
    }

    [Fact]
    public void All_BuiltInWordingFollowsItsOwnKeys()
    {
        foreach (var definition in SystemTemplates.All)
            Should.NotThrow(() => definition.EnsureSupports(
                definition.Translations()));
    }

    [Fact]
    public void All_BuiltInWordingNamesNoBrand()
    {
        var texts = SystemTemplates.All
            .SelectMany(x => x.Texts)
            .Select(x => $"{x.Subject} {x.Body}");

        foreach (var text in texts)
            text.ShouldNotContain("NovaCore", Case.Insensitive);
    }

    [Fact]
    public void Update_UnknownKey_Throws()
    {
        var template = VerificationCode();

        var error = Should.Throw<InvalidArgumentException>(() => template.Update(
            "Code",
            [Text("{{code}} {{userName}}")]));

        error.Message.ShouldContain("userName");
    }

    [Fact]
    public void Update_WithoutARequiredKey_Throws()
    {
        var template = VerificationCode();

        Should.Throw<InvalidArgumentException>(() => template.Update(
            "Code",
            [Text("Expires in {{expiresInMinutes}}")]));
    }

    [Fact]
    public void Update_OptionalKeyLeftOut_IsAccepted()
    {
        var template = VerificationCode();

        template.Update("Renamed", [Text("Your code: {{ code }}")]);

        template.Name.ShouldBe("Renamed");
    }

    [Fact]
    public void SystemTemplate_CannotBeDisabledOrDeleted()
    {
        var template = VerificationCode();

        Should.Throw<InvalidStateException>(() => template.Disable());
        Should.Throw<InvalidStateException>(() => template.EnsureCanBeDeleted());
    }

    [Fact]
    public void CustomTemplate_IsFreeToUseAnyKeyAndToBeRemoved()
    {
        var template = NotificationTemplate.Create(
            "promotion",
            "Promotion",
            ChannelType.Email,
            null,
            [Text("{{anything}}")]);

        template.IsSystem.ShouldBeFalse();
        Should.NotThrow(() => template.EnsureCanBeDeleted());
    }

    private static NotificationTemplate VerificationCode()
    {
        var definition = SystemTemplates.Find(
            SystemTemplates.EmailVerificationCode,
            ChannelType.Email)!;
        return NotificationTemplate.CreateSystem(
            definition,
            "Code",
            null,
            definition.Translations());
    }

    private static NotificationTemplateTranslation Text(string body)
        => NotificationTemplateTranslation.Create(
            "en",
            "Subject",
            body);
}

using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.UnitTests.Domain.Templates;

public sealed class NotificationTemplateTests
{
    [Theory]
    [InlineData("vi", "Chào")]
    [InlineData("fr", "Hello")]
    [InlineData(null, "Hello")]
    public void Translate_PicksWantedThenFallback(
        string? language,
        string subject)
    {
        var template = Create(
            Translation("en", "Hello"),
            Translation("vi", "Chào"));

        template.Translate(language, "en").Subject.ShouldBe(subject);
    }

    [Fact]
    public void Create_RepeatedLanguage_Throws()
    {
        Should.Throw<BusinessRuleException>(() => Create(
            Translation("en", "A"),
            Translation("EN", "B")));
    }

    private static NotificationTemplate Create(
        params NotificationTemplateTranslation[] translations)
        => NotificationTemplate.Create(
            "Welcome",
            "Welcome",
            ChannelType.Email,
            null,
            translations);

    private static NotificationTemplateTranslation Translation(
        string language,
        string subject)
        => NotificationTemplateTranslation.Create(
            language,
            subject,
            "Body");
}

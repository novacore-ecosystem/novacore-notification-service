using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.UnitTests.Application.Templates;

public sealed class TemplateRendererTests
{
    [Fact]
    public void Render_Email_EncodesValuesInBodyOnly()
    {
        var variables = new Dictionary<string, string>
        {
            ["name"] = "<a>",
        };

        var text = TemplateRenderer.Render(
            new TemplateText("Hi {{name}}", "<p>{{ name }}</p>"),
            ChannelType.Email,
            variables);

        text.Subject.ShouldBe("Hi <a>");
        text.Body.ShouldBe("<p>&lt;a&gt;</p>");
    }

    [Fact]
    public void Render_UnknownPlaceholder_BecomesEmpty()
    {
        var text = TemplateRenderer.Render(
            new TemplateText("s", "[{{missing}}]"),
            ChannelType.InApp,
            new Dictionary<string, string>());

        text.Body.ShouldBe("[]");
    }

    [Theory]
    [InlineData("vi", "Mã xác thực của bạn")]
    [InlineData("fr", "Your verification code")]
    [InlineData(null, "Your verification code")]
    public void SystemTemplates_TextFor_FallsBackToEnglish(
        string? language,
        string subject)
    {
        var definition = SystemTemplates.Find(
            SystemTemplates.EmailVerificationCode,
            ChannelType.Email);

        var text = definition!.TextFor(language, "en");

        text.Subject.ShouldBe(subject);
    }
}

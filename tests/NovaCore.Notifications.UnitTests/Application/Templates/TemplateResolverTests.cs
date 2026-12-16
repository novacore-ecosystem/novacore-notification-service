using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.UnitTests.Application.Templates;

public sealed class TemplateResolverTests
{
    private readonly INotificationTemplateReadService _templates = Substitute.For<INotificationTemplateReadService>();

    [Fact]
    public async Task RenderAsync_NothingStored_SendsTheBuiltInText()
    {
        var text = await RenderCodeAsync();

        text.Body.ShouldContain("123456");
    }

    [Fact]
    public async Task RenderAsync_StoredText_IsPreferred()
    {
        Store("Custom {{code}}");

        var text = await RenderCodeAsync();

        text.Body.ShouldBe("Custom 123456");
    }

    [Fact]
    public async Task RenderAsync_StoredTextLostTheCode_SendsTheBuiltInText()
    {
        // Built as a custom template, the only way to get wording the rules would refuse
        Store("Nothing to read here", "promotion");

        var text = await RenderCodeAsync();

        text.Body.ShouldContain("123456");
    }

    [Fact]
    public async Task RenderAsync_StoreFails_SendsTheBuiltInText()
    {
        _templates
            .FindForRenderAsync(
                default!,
                default,
                default,
                default)
            .ReturnsForAnyArgs<NotificationTemplate?>(_ => throw new InvalidOperationException("no table"));

        var text = await RenderCodeAsync();

        text.Body.ShouldContain("123456");
    }

    private void Store(
        string body,
        string code = SystemTemplates.EmailVerificationCode)
    {
        var translation = NotificationTemplateTranslation.Create(
            "en",
            "Subject",
            body);
        var template = NotificationTemplate.Create(
            code,
            "Name",
            ChannelType.Email,
            null,
            [translation]);
        _templates
            .FindForRenderAsync(
                default!,
                default,
                default,
                default)
            .ReturnsForAnyArgs(template);
    }

    private async Task<TemplateText> RenderCodeAsync()
    {
        var resolver = new TemplateResolver(
            _templates,
            Substitute.For<IAppLogger<TemplateResolver>>());
        var query = new TemplateQuery
        {
            Code = SystemTemplates.EmailVerificationCode,
            Channel = ChannelType.Email,
        };
        var variables = new Dictionary<string, string>
        {
            ["code"] = "123456",
        };

        var text = await resolver.RenderAsync(query, variables);

        return text.ShouldNotBeNull();
    }
}

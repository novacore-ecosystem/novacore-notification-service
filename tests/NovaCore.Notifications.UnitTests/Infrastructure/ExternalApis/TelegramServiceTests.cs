using System.Net;

using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram;
using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Apis;

using Refit;

namespace NovaCore.Notifications.UnitTests.Infrastructure.ExternalApis;

public sealed class TelegramServiceTests
{
    private static readonly IReadOnlyDictionary<string, string> _settings =
        new Dictionary<string, string>
        {
            ["botToken"] = "bot-secret",
        };

    [Fact]
    public async Task Send_PostsTheTextToTheChat()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """{"ok":true}""");

        await Service(handler).SendAsync(Dispatch(), _settings);

        handler.Request!.RequestUri!.AbsolutePath.ShouldBe("/botbot-secret/sendMessage");
        handler.Body.ShouldContain("\"chat_id\":\"chat-1\"");
        handler.Body.ShouldContain("Hello");
    }

    [Fact]
    public async Task Send_WithoutBotToken_Throws()
    {
        var service = Service(new StubHandler(HttpStatusCode.OK, "{}"));

        var send = () => service.SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        await send.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Send_HttpFailure_ThrowsWithoutTheToken()
    {
        var service = Service(new StubHandler(HttpStatusCode.BadRequest, """{"ok":false}"""));

        var send = () => service.SendAsync(Dispatch(), _settings);

        var error = await send.ShouldThrowAsync<InvalidOperationException>();
        error.Message.ShouldContain("400");
        error.Message.ShouldNotContain("bot-secret");
    }

    private static TelegramService Service(StubHandler handler)
    {
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri(TelegramConstants.ApiUrl),
        };

        return new TelegramService(RestService.For<ITelegramBotApi>(client));
    }

    private static NotificationDispatch Dispatch()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Telegram,
            Recipient = "chat-1",
            Subject = "Subject",
            Body = "Hello",
            ReferenceType = "t",
            ReferenceId = "1",
        };

        return NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }
}

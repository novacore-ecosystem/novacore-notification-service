using System.Net;
using System.Text;
using NovaCore.Notifications.Infrastructure.Delivery;

namespace NovaCore.Notifications.UnitTests.Infrastructure;

public sealed class ZaloChannelSenderTests
{
    private static readonly IReadOnlyDictionary<string, string> _settings =
        new Dictionary<string, string>
        {
            ["accessToken"] = "secret-token",
        };

    [Fact]
    public async Task Send_PostsTheMessageWithTheTokenInTheHeader()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """{"error":0,"message":"Success"}""");

        await Sender(handler).SendAsync(Dispatch(), _settings);

        handler.Request!.Method.ShouldBe(HttpMethod.Post);
        handler.Request.Headers.GetValues("access_token").Single().ShouldBe("secret-token");
        handler.Body.ShouldContain("zalo-user-1");
        handler.Body.ShouldContain("Hello");
    }

    [Fact]
    public async Task Send_WithoutAccessToken_Throws()
    {
        var sender = Sender(new StubHandler(HttpStatusCode.OK, "{}"));

        var send = () => sender.SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        await send.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Send_ErrorInTheBody_ThrowsWithoutTheToken()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """{"error":-233,"message":"expired"}""");
        var sender = Sender(handler);

        var send = () => sender.SendAsync(Dispatch(), _settings);

        var error = await send.ShouldThrowAsync<InvalidOperationException>();
        error.Message.ShouldContain("-233");
        error.Message.ShouldNotContain("secret-token");
    }

    [Fact]
    public async Task Send_HttpFailure_Throws()
    {
        var sender = Sender(new StubHandler(HttpStatusCode.BadGateway, ""));

        var send = () => sender.SendAsync(Dispatch(), _settings);

        await send.ShouldThrowAsync<InvalidOperationException>();
    }

    private static ZaloChannelSender Sender(StubHandler handler)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory
            .CreateClient(ZaloChannelSender.ClientName)
            .Returns(new HttpClient(handler));

        return new ZaloChannelSender(factory);
    }

    private static NotificationDispatch Dispatch()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Zalo,
            Recipient = "zalo-user-1",
            Subject = "",
            Body = "Hello",
            ReferenceType = "t",
            ReferenceId = "1",
        };

        return NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }

    private sealed class StubHandler(
        HttpStatusCode status,
        string content) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string Body { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken ct)
        {
            Request = request;
            Body = request.Content is null
                ? ""
                : await request.Content.ReadAsStringAsync(ct);

            return new HttpResponseMessage(status)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json"),
            };
        }
    }
}

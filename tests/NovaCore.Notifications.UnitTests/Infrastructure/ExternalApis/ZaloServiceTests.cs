using System.Net;

using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo;
using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Apis;

using Refit;

namespace NovaCore.Notifications.UnitTests.Infrastructure.ExternalApis;

public sealed class ZaloServiceTests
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

        await Service(handler).SendAsync(Dispatch(), _settings);

        handler.Request!.Method.ShouldBe(HttpMethod.Post);
        handler.Request.Headers.GetValues("access_token").Single().ShouldBe("secret-token");
        handler.Body.ShouldContain("zalo-user-1");
        handler.Body.ShouldContain("Hello");
    }

    [Fact]
    public async Task Send_WithoutAccessToken_Throws()
    {
        var service = Service(new StubHandler(HttpStatusCode.OK, "{}"));

        var send = () => service.SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        await send.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Send_ErrorInTheBody_ThrowsWithoutTheToken()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """{"error":-233,"message":"expired"}""");
        var service = Service(handler);

        var send = () => service.SendAsync(Dispatch(), _settings);

        var error = await send.ShouldThrowAsync<InvalidOperationException>();
        error.Message.ShouldContain("-233");
        error.Message.ShouldNotContain("secret-token");
    }

    [Fact]
    public async Task Send_HttpFailure_Throws()
    {
        var service = Service(new StubHandler(HttpStatusCode.BadGateway, ""));

        var send = () => service.SendAsync(Dispatch(), _settings);

        await send.ShouldThrowAsync<InvalidOperationException>();
    }

    private static ZaloService Service(StubHandler handler)
    {
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri(ZaloConstants.ApiUrl),
        };

        return new ZaloService(RestService.For<IZaloOaApiV3>(client));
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
}

using System.Net;
using System.Text;

namespace NovaCore.Notifications.UnitTests.Infrastructure.ExternalApis;

internal sealed class StubHandler(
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
            RequestMessage = request,
            Content = new StringContent(content, Encoding.UTF8, "application/json"),
        };
    }
}

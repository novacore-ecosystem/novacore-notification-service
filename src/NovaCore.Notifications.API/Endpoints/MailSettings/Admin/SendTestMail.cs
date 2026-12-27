using NovaCore.Notifications.API.Security;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Features.MailSettings.Commands.SendTestMail;

namespace NovaCore.Notifications.API.Endpoints.MailSettings.Admin;

public sealed record SendTestMailRequest(string To);

public sealed class SendTestMailEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Send Test Mail API",
        "",
        "## User story",
        "As a platform operator, I check that the saved settings deliver mail.",
        "",
        "## Notes",
        "- Requires permission `notification-service:mail-settings:manage` and a platform account.",
        "- Uses the saved settings, so save first.",
        "- The answer says whether it was sent, switched off, or refused with the provider message.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/mail-settings/test", async (
            [FromBody] SendTestMailRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendTestMailCommand(request.To);
            var outcome = await sender.Send(command, ct);
            return ApiResponse<MailOutcome>.Ok(outcome);
        })
        .WithTags("Mail Settings (Platform)")
        .RequirePermissions(NotificationsPermissions.MailSettings.Manage)
        .AddEndpointFilter<HostOperatorFilter>()
        .WithSummary("Notifications_SendTestMail")
        .WithDisplayName("Send Test Mail API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MailOutcome>>();
    }
}

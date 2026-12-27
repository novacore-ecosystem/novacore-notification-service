using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.Notifications.API.Security;
using NovaCore.Notifications.Application.Features.MailSettings.Commands.SaveMailSettings;

namespace NovaCore.Notifications.API.Endpoints.MailSettings.Admin;

public sealed record SaveMailSettingsRequest(
    bool IsEnabled,
    string SenderEmail,
    string SenderName,
    [Sensitive(visibleTail: 4)] string? ApiKey);

public sealed class SaveMailSettingsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Save Mail Settings API",
        "",
        "## User story",
        "As a platform operator, I set up how the platform sends email.",
        "",
        "## Notes",
        "- Requires permission `notification-service:mail-settings:update` and a platform account.",
        "- Send `apiKey` only to set or replace the key; leave it empty to keep the stored one.",
        "- Switching sending on needs a key and a sender address.",
        "- The change applies to the next mail, without a restart.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/mail-settings", async (
            [FromBody] SaveMailSettingsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SaveMailSettingsCommand(
                request.IsEnabled,
                request.SenderEmail,
                request.SenderName,
                request.ApiKey);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Mail Settings (Platform)")
        .RequirePermissions(NotificationsPermissions.MailSettings.Update)
        .AddEndpointFilter<HostOperatorFilter>()
        .WithSummary("Notifications_SaveMailSettings")
        .WithDisplayName("Save Mail Settings API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}

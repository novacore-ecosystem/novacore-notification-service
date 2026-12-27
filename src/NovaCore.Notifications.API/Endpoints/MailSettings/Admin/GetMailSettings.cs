using NovaCore.Notifications.API.Security;
using NovaCore.Notifications.Application.Features.MailSettings.DTOs;
using NovaCore.Notifications.Application.Features.MailSettings.Queries.GetMailSettings;

namespace NovaCore.Notifications.API.Endpoints.MailSettings.Admin;

public sealed class GetMailSettingsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Mail Settings API",
        "",
        "## User story",
        "As a platform operator, I see how the platform sends email.",
        "",
        "## Notes",
        "- Requires permission `notification-service:mail-settings:view` and a platform account.",
        "- The provider key is never returned, only whether one is stored.",
        "- `isSaved` is false while the service still uses its configuration.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/mail-settings", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetMailSettingsQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<MailSettingsDto>.Ok(result);
        })
        .WithTags("Mail Settings (Platform)")
        .RequirePermissions(NotificationsPermissions.MailSettings.View)
        .AddEndpointFilter<HostOperatorFilter>()
        .WithSummary("Notifications_GetMailSettings")
        .WithDisplayName("Get Mail Settings API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MailSettingsDto>>();
    }
}

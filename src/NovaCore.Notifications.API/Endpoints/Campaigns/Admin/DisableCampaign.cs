using NovaCore.Notifications.Application.Features.Campaigns.Commands.DisableCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class DisableCampaignEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Campaign API",
        "",
        "## User story",
        "As a user with the right permission, I can disable campaign.",
        "",
        "## Notes",
        "- Requires permission `notification-campaign:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/campaigns/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableCampaignCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Campaigns (Admin)")
        .RequirePermissions(NotificationsPermissions.Campaign.Manage)
        .WithSummary("Notifications_DisableCampaign")
        .WithDisplayName("Disable Campaign API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

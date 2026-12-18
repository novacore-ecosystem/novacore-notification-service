using NovaCore.Notifications.Application.Features.Campaigns.Commands.PauseCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class PauseCampaignEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Pause Campaign API",
        "",
        "## User story",
        "As a user with the right permission, I can pause campaign.",
        "",
        "## Notes",
        "- Requires permission `notification-campaign:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/campaigns/{id:guid}/pause", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PauseCampaignCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Campaigns (Admin)")
        .RequirePermissions(NotificationsPermissions.Campaign.Manage)
        .WithSummary("Notifications_PauseCampaign")
        .WithDisplayName("Pause Campaign API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

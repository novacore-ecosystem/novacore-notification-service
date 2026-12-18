using NovaCore.Notifications.Application.Features.Campaigns.DTOs;
using NovaCore.Notifications.Application.Features.Campaigns.Queries.ListCampaigns;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class ListCampaignsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Campaigns API",
        "",
        "## User story",
        "As a user with the right permission, I can list campaigns.",
        "",
        "## Notes",
        "- Requires permission `notification-campaign:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/campaigns", async (
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCampaignsQuery(
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<CampaignDto>>.Ok(response);
        })
        .WithTags("Campaigns (Admin)")
        .RequirePermissions(NotificationsPermissions.Campaign.View)
        .WithSummary("Notifications_ListCampaigns")
        .WithDisplayName("List Campaigns API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<CampaignDto>>>();
    }
}

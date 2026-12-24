using NovaCore.Notifications.Application.Features.Campaigns.DTOs;
using NovaCore.Notifications.Application.Features.Campaigns.Queries.GetCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class GetCampaignEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Campaign API",
        "",
        "## User story",
        "As a marketer, I read one campaign with its targets and status.",
        "",
        "## Notes",
        "- Requires permission `notification-service:campaigns:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/campaigns/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCampaignQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<CampaignDto>.Ok(response);
        })
        .WithTags("Campaigns (Admin)")
        .RequirePermissions(NotificationsPermissions.Campaign.View)
        .WithSummary("Notifications_GetCampaign")
        .WithDisplayName("Get Campaign API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CampaignDto>>();
    }
}

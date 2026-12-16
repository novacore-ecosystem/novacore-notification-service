using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Campaigns.DTOs;
using NovaCore.Notifications.Application.Features.Campaigns.Queries.GetCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class GetCampaignEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/campaigns/{id:guid}",
                async (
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
            .Produces<ApiResponse<CampaignDto>>();
    }
}

using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Campaigns.Commands.PauseCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class PauseCampaignEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/campaigns/{id:guid}/pause",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}

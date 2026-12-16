using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Campaigns.Commands.ActivateCampaign;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed class ActivateCampaignEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/campaigns/{id:guid}/activate",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ActivateCampaignCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Campaigns (Admin)")
            .RequirePermissions(NotificationsPermissions.Campaign.Manage)
            .WithSummary("Notifications_ActivateCampaign")
            .WithDisplayName("Activate Campaign API")
            .Produces<ApiResponse<Guid>>();
    }
}

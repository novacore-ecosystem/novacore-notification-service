using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Campaigns.Commands.UpdateCampaign;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed record UpdateCampaignRequest(
    string Name,
    string? Description,
    Guid GroupId,
    CampaignExecutionType ExecutionType,
    DateTime StartAt,
    DateTime? EndAt,
    string? CronExpression,
    NotificationTarget[] Targets);

public sealed class UpdateCampaignEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/campaigns/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateCampaignRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateCampaignCommand(
                        id,
                        request.Name,
                        request.Description,
                        request.GroupId,
                        request.ExecutionType,
                        request.StartAt,
                        request.EndAt,
                        request.CronExpression,
                        request.Targets);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Campaigns (Admin)")
            .RequirePermissions(NotificationsPermissions.Campaign.Manage)
            .WithSummary("Notifications_UpdateCampaign")
            .WithDisplayName("Update Campaign API")
            .Produces<ApiResponse<Guid>>();
    }
}

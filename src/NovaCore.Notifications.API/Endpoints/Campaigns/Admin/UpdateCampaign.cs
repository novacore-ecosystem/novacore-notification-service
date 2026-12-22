using NovaCore.Notifications.Application.Features.Campaigns.Commands.UpdateCampaign;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Common;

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
    private readonly string[] API_DESC = [
        "# Update Campaign API",
        "",
        "## User story",
        "As a marketer, I change a campaign's group, schedule or targets.",
        "",
        "## Notes",
        "- Requires permission `notification-service:campaigns:manage`.",
        "- Route values: `id`.",
        "- Same rules as create: existing `groupId`, valid `cronExpression`, at least one target.",
        "",
        "## Values",
        "- `executionType`: `Once` | `Recurring`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/campaigns/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

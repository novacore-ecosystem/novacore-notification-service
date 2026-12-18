using NovaCore.Notifications.Application.Features.Campaigns.Commands.CreateCampaign;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.API.Endpoints.Campaigns.Admin;

public sealed record CreateCampaignRequest(
    string Name,
    string? Description,
    Guid GroupId,
    CampaignExecutionType ExecutionType,
    DateTime StartAt,
    DateTime? EndAt,
    string? CronExpression,
    NotificationTarget[] Targets);

public sealed class CreateCampaignEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Campaign API",
        "",
        "## User story",
        "As a user with the right permission, I can create campaign.",
        "",
        "## Notes",
        "- Requires permission `notification-campaign:manage`.",
        "",
        "## Values",
        "- `executionType`: `Once` | `Recurring`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/campaigns", async (
            [FromBody] CreateCampaignRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateCampaignCommand(
                request.Name,
                request.Description,
                request.GroupId,
                request.ExecutionType,
                request.StartAt,
                request.EndAt,
                request.CronExpression,
                request.Targets);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Campaigns (Admin)")
        .RequirePermissions(NotificationsPermissions.Campaign.Manage)
        .WithSummary("Notifications_CreateCampaign")
        .WithDisplayName("Create Campaign API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

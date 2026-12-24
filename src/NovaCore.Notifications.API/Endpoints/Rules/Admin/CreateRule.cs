using NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;
using NovaCore.Notifications.Domain.Common;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed record CreateRuleRequest(
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets);

public sealed class CreateRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Rule API",
        "",
        "## User story",
        "As an administrator, I send notifications automatically when a system event happens.",
        "",
        "## Notes",
        "- Requires permission `notification-service:rules:manage`.",
        "- `eventType` must be one of the values from the rule events endpoint. `targets` lists channel and template pairs.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/rules", async (
            [FromBody] CreateRuleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateRuleCommand(
                request.Name,
                request.Description,
                request.EventType,
                request.Targets);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_CreateRule")
        .WithDisplayName("Create Rule API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

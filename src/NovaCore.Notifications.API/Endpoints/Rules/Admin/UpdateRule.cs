using NovaCore.Notifications.Application.Features.Rules.Commands.UpdateRule;
using NovaCore.Notifications.Domain.Common;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed record UpdateRuleRequest(
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets);

public sealed class UpdateRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Rule API",
        "",
        "## User story",
        "As an administrator, I change a rule's name, event or targets.",
        "",
        "## Notes",
        "- Requires permission `notification-service:rules:manage`.",
        "- Route values: `id`.",
        "- `eventType` must be one of the values from the rule events endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/rules/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateRuleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateRuleCommand(
                id,
                request.Name,
                request.Description,
                request.EventType,
                request.Targets);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_UpdateRule")
        .WithDisplayName("Update Rule API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

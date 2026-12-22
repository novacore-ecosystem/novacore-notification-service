using NovaCore.Notifications.Application.Features.Rules.Commands.DeleteRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class DeleteRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Rule API",
        "",
        "## User story",
        "As an administrator, I delete a notification rule.",
        "",
        "## Notes",
        "- Requires permission `notification-service:rules:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/rules/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteRuleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_DeleteRule")
        .WithDisplayName("Delete Rule API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

using NovaCore.Notifications.Application.Features.Rules.Commands.DisableRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class DisableRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Rule API",
        "",
        "## User story",
        "As a user with the right permission, I can disable rule.",
        "",
        "## Notes",
        "- Requires permission `notification-rule:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/rules/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableRuleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_DisableRule")
        .WithDisplayName("Disable Rule API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

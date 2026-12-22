using NovaCore.Notifications.Application.Features.Rules.Commands.EnableRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class EnableRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Rule API",
        "",
        "## User story",
        "As an administrator, I turn a rule on.",
        "",
        "## Notes",
        "- Requires permission `notification-service:rules:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/rules/{id:guid}/enable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new EnableRuleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_EnableRule")
        .WithDisplayName("Enable Rule API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

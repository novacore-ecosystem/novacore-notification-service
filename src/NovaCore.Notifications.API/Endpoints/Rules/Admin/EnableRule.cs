using NovaCore.Notifications.Application.Features.Rules.Commands.EnableRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class EnableRuleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Rule API",
        "",
        "## User story",
        "As a user with the right permission, I can enable rule.",
        "",
        "## Notes",
        "- Requires permission `notification-rule:manage`.",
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

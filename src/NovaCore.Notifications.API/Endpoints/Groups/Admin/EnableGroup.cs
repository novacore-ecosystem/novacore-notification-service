using NovaCore.Notifications.Application.Features.Groups.Commands.EnableGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class EnableGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Group API",
        "",
        "## User story",
        "As a user with the right permission, I can enable group.",
        "",
        "## Notes",
        "- Requires permission `notification-group:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/groups/{id:guid}/enable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new EnableGroupCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Groups (Admin)")
        .RequirePermissions(NotificationsPermissions.Group.Manage)
        .WithSummary("Notifications_EnableGroup")
        .WithDisplayName("Enable Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

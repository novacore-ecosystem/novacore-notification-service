using NovaCore.Notifications.Application.Features.Groups.Commands.DisableGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class DisableGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Group API",
        "",
        "## User story",
        "As a user with the right permission, I can disable group.",
        "",
        "## Notes",
        "- Requires permission `notification-group:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/groups/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableGroupCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Groups (Admin)")
        .RequirePermissions(NotificationsPermissions.Group.Manage)
        .WithSummary("Notifications_DisableGroup")
        .WithDisplayName("Disable Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

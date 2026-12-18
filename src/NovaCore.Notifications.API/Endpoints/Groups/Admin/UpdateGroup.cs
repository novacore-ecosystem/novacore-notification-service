using NovaCore.Notifications.Application.Features.Groups.Commands.UpdateGroup;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed record UpdateGroupRequest(
    string Name,
    string? Description,
    AudienceType AudienceType,
    Guid[]? UserIds,
    string[]? Roles);

public sealed class UpdateGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Group API",
        "",
        "## User story",
        "As a user with the right permission, I can update group.",
        "",
        "## Notes",
        "- Requires permission `notification-group:manage`.",
        "- Route values: `id`.",
        "",
        "## Values",
        "- `audienceType`: `All` | `Roles` | `SpecificUsers`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/groups/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateGroupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateGroupCommand(
                id,
                request.Name,
                request.Description,
                request.AudienceType,
                request.UserIds,
                request.Roles);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Groups (Admin)")
        .RequirePermissions(NotificationsPermissions.Group.Manage)
        .WithSummary("Notifications_UpdateGroup")
        .WithDisplayName("Update Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

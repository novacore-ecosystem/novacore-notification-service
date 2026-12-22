using NovaCore.Notifications.Application.Features.Groups.Commands.CreateGroup;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed record CreateGroupRequest(
    string Name,
    string? Description,
    AudienceType AudienceType,
    Guid[]? UserIds,
    string[]? Roles);

public sealed class CreateGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Group API",
        "",
        "## User story",
        "As a marketer, I define an audience of users.",
        "",
        "## Notes",
        "- Requires permission `notification-service:groups:manage`.",
        "- `audienceType` `All` targets everyone, `Roles` uses `roles`, `SpecificUsers` uses `userIds`.",
        "",
        "## Values",
        "- `audienceType`: `All` | `Roles` | `SpecificUsers`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/groups", async (
            [FromBody] CreateGroupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateGroupCommand(
                request.Name,
                request.Description,
                request.AudienceType,
                request.UserIds,
                request.Roles);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Groups (Admin)")
        .RequirePermissions(NotificationsPermissions.Group.Manage)
        .WithSummary("Notifications_CreateGroup")
        .WithDisplayName("Create Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

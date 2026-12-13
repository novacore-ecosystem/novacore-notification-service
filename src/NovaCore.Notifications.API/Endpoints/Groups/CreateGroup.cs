using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.Commands.CreateGroup;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.API.Endpoints.Groups;

public sealed record CreateGroupRequest(
    string Name,
    string? Description,
    AudienceType AudienceType,
    Guid[]? UserIds,
    string[]? Roles);

public sealed class CreateGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/groups", async (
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
        .WithTags("Groups")
        .RequirePermissions(NotificationsPermissions.Group.Manage)
        .WithSummary("Notifications_CreateGroup")
        .WithDisplayName("Create Group API")
        .Produces<ApiResponse<Guid>>();
    }
}

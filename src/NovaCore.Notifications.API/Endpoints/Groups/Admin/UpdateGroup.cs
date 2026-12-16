using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.Commands.UpdateGroup;
using NovaCore.Notifications.Domain.Enums;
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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/groups/{id:guid}",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}

using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.Commands.EnableGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class EnableGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/groups/{id:guid}/enable",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}

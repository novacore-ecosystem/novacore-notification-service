using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.Commands.DisableGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class DisableGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/groups/{id:guid}/disable",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}

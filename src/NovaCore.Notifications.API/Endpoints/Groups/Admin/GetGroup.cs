using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.DTOs;
using NovaCore.Notifications.Application.Features.Groups.Queries.GetGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class GetGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/groups/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetGroupQuery(id);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<GroupDto>.Ok(response);
                })
            .WithTags("Groups (Admin)")
            .RequirePermissions(NotificationsPermissions.Group.View)
            .WithSummary("Notifications_GetGroup")
            .WithDisplayName("Get Group API")
            .Produces<ApiResponse<GroupDto>>();
    }
}

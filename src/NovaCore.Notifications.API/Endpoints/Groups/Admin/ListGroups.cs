using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Groups.DTOs;
using NovaCore.Notifications.Application.Features.Groups.Queries.ListGroups;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class ListGroupsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/groups",
                async (
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListGroupsQuery(page ?? 1, pageSize ?? 20);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<GroupDto>>.Ok(response);
                })
            .WithTags("Groups (Admin)")
            .RequirePermissions(NotificationsPermissions.Group.View)
            .WithSummary("Notifications_ListGroups")
            .WithDisplayName("List Groups API")
            .Produces<ApiResponse<PaginatedResult<GroupDto>>>();
    }
}

using NovaCore.Notifications.Application.Features.Groups.DTOs;
using NovaCore.Notifications.Application.Features.Groups.Queries.GetGroup;

namespace NovaCore.Notifications.API.Endpoints.Groups.Admin;

public sealed class GetGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Group API",
        "",
        "## User story",
        "As a user with the right permission, I can get group.",
        "",
        "## Notes",
        "- Requires permission `notification-group:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/groups/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<GroupDto>>();
    }
}

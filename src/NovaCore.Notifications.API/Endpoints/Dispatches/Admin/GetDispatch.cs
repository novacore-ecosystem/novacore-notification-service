using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatch;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class GetDispatchEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Dispatch API",
        "",
        "## User story",
        "As an operator, I read one dispatch with its attempts and result.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/dispatches/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetDispatchQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<DispatchDetailDto>.Ok(response);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.View)
        .WithSummary("Notifications_GetDispatch")
        .WithDisplayName("Get Dispatch API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<DispatchDetailDto>>();
    }
}

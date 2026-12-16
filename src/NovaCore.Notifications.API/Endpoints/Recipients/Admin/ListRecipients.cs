using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Recipients.DTOs;
using NovaCore.Notifications.Application.Features.Recipients.Queries.ListRecipients;

namespace NovaCore.Notifications.API.Endpoints.Recipients.Admin;

public sealed class ListRecipientsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/recipients",
                async (
                    [FromQuery] string? search,
                    [FromQuery] string? role,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListRecipientsQuery(
                        search,
                        role,
                        page ?? 1,
                        pageSize ?? 20);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<RecipientDto>>.Ok(response);
                })
            .WithTags("Recipients (Admin)")
            .RequirePermissions(NotificationsPermissions.Group.View)
            .WithSummary("Notifications_ListRecipients")
            .WithDisplayName("List Recipients API")
            .Produces<ApiResponse<PaginatedResult<RecipientDto>>>();
    }
}

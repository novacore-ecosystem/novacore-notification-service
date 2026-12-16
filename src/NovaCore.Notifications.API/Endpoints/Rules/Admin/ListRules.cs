using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.DTOs;
using NovaCore.Notifications.Application.Features.Rules.Queries.ListRules;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class ListRulesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/rules",
                async (
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListRulesQuery(page ?? 1, pageSize ?? 20);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<RuleDto>>.Ok(response);
                })
            .WithTags("Rules (Admin)")
            .RequirePermissions(NotificationsPermissions.Rule.View)
            .WithSummary("Notifications_ListRules")
            .WithDisplayName("List Rules API")
            .Produces<ApiResponse<PaginatedResult<RuleDto>>>();
    }
}

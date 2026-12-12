using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.DTOs;
using NovaCore.Notifications.Application.Features.Rules.Queries.ListRules;

namespace NovaCore.Notifications.API.Endpoints.Rules;

public sealed class ListRulesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/rules", async (
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListRulesQuery(page ?? 1, pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<RuleDto>>.Ok(response);
        })
        .WithTags("Rules")
        .RequirePermissions(NotificationsPermissions.Rule.View)
        .WithSummary("Notifications_ListRules")
        .WithDisplayName("List Rules API")
        .Produces<ApiResponse<PaginatedResult<RuleDto>>>();
    }
}

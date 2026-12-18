using NovaCore.Notifications.Application.Features.Rules.DTOs;
using NovaCore.Notifications.Application.Features.Rules.Queries.ListRules;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class ListRulesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Rules API",
        "",
        "## User story",
        "As a user with the right permission, I can list rules.",
        "",
        "## Notes",
        "- Requires permission `notification-rule:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/rules", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<RuleDto>>>();
    }
}

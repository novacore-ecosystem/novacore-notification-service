using NovaCore.Notifications.Application.Common.Events;
using NovaCore.Notifications.Application.Features.Rules.Queries.ListRuleEvents;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class ListRuleEventsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Rule Events API",
        "",
        "## User story",
        "As an administrator, I list the events a rule can react to.",
        "",
        "## Notes",
        "- Requires permission `notification-service:rules:view`.",
        "- Use these values for `eventType`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/rules/events", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListRuleEventsQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<RuleEvent[]>.Ok(response);
        })
        .WithTags("Rules (Admin)")
        .RequirePermissions(NotificationsPermissions.Rule.View)
        .WithSummary("Notifications_ListRuleEvents")
        .WithDisplayName("List Rule Events API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<RuleEvent[]>>();
    }
}

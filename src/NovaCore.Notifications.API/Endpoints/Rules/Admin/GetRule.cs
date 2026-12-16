using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.DTOs;
using NovaCore.Notifications.Application.Features.Rules.Queries.GetRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class GetRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/rules/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetRuleQuery(id);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<RuleDto>.Ok(response);
                })
            .WithTags("Rules (Admin)")
            .RequirePermissions(NotificationsPermissions.Rule.View)
            .WithSummary("Notifications_GetRule")
            .WithDisplayName("Get Rule API")
            .Produces<ApiResponse<RuleDto>>();
    }
}

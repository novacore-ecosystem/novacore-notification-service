using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.Commands.EnableRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class EnableRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/rules/{id:guid}/enable",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new EnableRuleCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Rules (Admin)")
            .RequirePermissions(NotificationsPermissions.Rule.Manage)
            .WithSummary("Notifications_EnableRule")
            .WithDisplayName("Enable Rule API")
            .Produces<ApiResponse<Guid>>();
    }
}

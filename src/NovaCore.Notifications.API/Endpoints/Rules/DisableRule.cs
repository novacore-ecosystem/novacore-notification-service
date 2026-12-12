using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.Commands.DisableRule;

namespace NovaCore.Notifications.API.Endpoints.Rules;

public sealed class DisableRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/rules/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableRuleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_DisableRule")
        .WithDisplayName("Disable Rule API")
        .Produces<ApiResponse<Guid>>();
    }
}

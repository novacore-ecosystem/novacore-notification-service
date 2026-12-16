using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.Commands.UpdateRule;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed record UpdateRuleRequest(
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets);

public sealed class UpdateRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/rules/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateRuleRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateRuleCommand(
                        id,
                        request.Name,
                        request.Description,
                        request.EventType,
                        request.Targets);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Rules (Admin)")
            .RequirePermissions(NotificationsPermissions.Rule.Manage)
            .WithSummary("Notifications_UpdateRule")
            .WithDisplayName("Update Rule API")
            .Produces<ApiResponse<Guid>>();
    }
}

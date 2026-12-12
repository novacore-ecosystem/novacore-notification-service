using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.API.Endpoints.Rules;

public sealed record CreateRuleRequest(
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets);

public sealed class CreateRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/rules", async (
            [FromBody] CreateRuleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateRuleCommand(
                request.Name,
                request.Description,
                request.EventType,
                request.Targets);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Rules")
        .RequirePermissions(NotificationsPermissions.Rule.Manage)
        .WithSummary("Notifications_CreateRule")
        .WithDisplayName("Create Rule API")
        .Produces<ApiResponse<Guid>>();
    }
}

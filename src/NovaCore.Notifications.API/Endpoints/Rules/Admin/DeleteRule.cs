using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Rules.Commands.DeleteRule;

namespace NovaCore.Notifications.API.Endpoints.Rules.Admin;

public sealed class DeleteRuleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/rules/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteRuleCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Rules (Admin)")
            .RequirePermissions(NotificationsPermissions.Rule.Manage)
            .WithSummary("Notifications_DeleteRule")
            .WithDisplayName("Delete Rule API")
            .Produces<ApiResponse<Guid>>();
    }
}

using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.Commands.DeleteTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class DeleteTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/templates/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteTemplateCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.Manage)
            .WithSummary("Notifications_DeleteTemplate")
            .WithDisplayName("Delete Template API")
            .Produces<ApiResponse<Guid>>();
    }
}

using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.Commands.UpdateTemplate;
using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record UpdateTemplateRequest(
    string Name,
    TemplateTranslationDto[] Translations);

public sealed class UpdateTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/templates/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateTemplateRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateTemplateCommand(
                        id,
                        request.Name,
                        request.Translations);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.Manage)
            .WithSummary("Notifications_UpdateTemplate")
            .WithDisplayName("Update Template API")
            .Produces<ApiResponse<Guid>>();
    }
}

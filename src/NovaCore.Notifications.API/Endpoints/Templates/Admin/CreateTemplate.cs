using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.Commands.CreateTemplate;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record CreateTemplateRequest(
    string Code,
    string Name,
    ChannelType Channel,
    Guid? AppId,
    TemplateTranslationDto[] Translations);

public sealed class CreateTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/templates",
                async (
                    [FromBody] CreateTemplateRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateTemplateCommand(
                        request.Code,
                        request.Name,
                        request.Channel,
                        request.AppId,
                        request.Translations);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.Manage)
            .WithSummary("Notifications_CreateTemplate")
            .WithDisplayName("Create Template API")
            .Produces<ApiResponse<Guid>>();
    }
}

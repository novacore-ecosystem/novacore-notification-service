using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Application.Features.Templates.Queries.GetTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class GetTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/templates/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetTemplateQuery(id);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<TemplateDto>.Ok(response);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.View)
            .WithSummary("Notifications_GetTemplate")
            .WithDisplayName("Get Template API")
            .Produces<ApiResponse<TemplateDto>>();
    }
}

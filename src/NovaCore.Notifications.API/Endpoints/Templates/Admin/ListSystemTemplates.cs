using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Application.Features.Templates.Queries.ListSystemTemplates;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class ListSystemTemplatesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/templates/system",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListSystemTemplatesQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<SystemTemplateDto[]>.Ok(response);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.View)
            .WithSummary("Notifications_ListSystemTemplates")
            .WithDisplayName("List System Templates API")
            .Produces<ApiResponse<SystemTemplateDto[]>>();
    }
}

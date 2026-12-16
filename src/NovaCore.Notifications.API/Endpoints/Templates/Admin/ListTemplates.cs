using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Application.Features.Templates.Queries.ListTemplates;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class ListTemplatesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/templates",
                async (
                    [FromQuery] ChannelType? channel,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListTemplatesQuery(
                        channel,
                        page ?? 1,
                        pageSize ?? 20);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<TemplateDto>>.Ok(response);
                })
            .WithTags("Templates (Admin)")
            .RequirePermissions(NotificationsPermissions.Template.View)
            .WithSummary("Notifications_ListTemplates")
            .WithDisplayName("List Templates API")
            .Produces<ApiResponse<PaginatedResult<TemplateDto>>>();
    }
}

using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Application.Features.Templates.Queries.GetTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class GetTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Template API",
        "",
        "## User story",
        "As a marketer, I read one template with its translations.",
        "",
        "## Notes",
        "- Requires permission `notification-service:templates:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/templates/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TemplateDto>>();
    }
}

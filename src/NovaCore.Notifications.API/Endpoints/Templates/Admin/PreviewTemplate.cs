using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Application.Features.Templates.Queries.PreviewTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record PreviewTemplateRequest(
    string? Language,
    Dictionary<string, string>? Variables);

public sealed class PreviewTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Preview Template API",
        "",
        "## User story",
        "As a marketer, I see how a template renders with sample values.",
        "",
        "## Notes",
        "- Requires permission `notification-service:templates:view`.",
        "- Route values: `id`.",
        "- `language` picks the translation; `variables` fills the placeholders. Nothing is sent.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/templates/{id:guid}/preview", async (
            [FromRoute] Guid id,
            [FromBody] PreviewTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new PreviewTemplateQuery(
                id,
                request.Language,
                request.Variables);
            var response = await sender.Send(query, ct);
            return ApiResponse<TemplateText>.Ok(response);
        })
        .WithTags("Templates (Admin)")
        .RequirePermissions(NotificationsPermissions.Template.View)
        .WithSummary("Notifications_PreviewTemplate")
        .WithDisplayName("Preview Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TemplateText>>();
    }
}

using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Application.Features.Templates.Queries.PreviewTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record PreviewTemplateRequest(
    string? Language,
    Dictionary<string, string>? Variables);

public sealed class PreviewTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/templates/{id:guid}/preview",
                async (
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
            .Produces<ApiResponse<TemplateText>>();
    }
}

using NovaCore.Notifications.Application.Features.Templates.Commands.DisableTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class DisableTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Template API",
        "",
        "## User story",
        "As a user with the right permission, I can disable template.",
        "",
        "## Notes",
        "- Requires permission `notification-template:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/templates/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableTemplateCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Templates (Admin)")
        .RequirePermissions(NotificationsPermissions.Template.Manage)
        .WithSummary("Notifications_DisableTemplate")
        .WithDisplayName("Disable Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

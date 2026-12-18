using NovaCore.Notifications.Application.Features.Templates.Commands.EnableTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class EnableTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Template API",
        "",
        "## User story",
        "As a user with the right permission, I can enable template.",
        "",
        "## Notes",
        "- Requires permission `notification-template:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/templates/{id:guid}/enable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new EnableTemplateCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Templates (Admin)")
        .RequirePermissions(NotificationsPermissions.Template.Manage)
        .WithSummary("Notifications_EnableTemplate")
        .WithDisplayName("Enable Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

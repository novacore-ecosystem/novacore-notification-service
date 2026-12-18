using NovaCore.Notifications.Application.Features.Templates.Commands.SendTestTemplate;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record SendTestTemplateRequest(
    string Recipient,
    string? Language,
    Dictionary<string, string>? Variables);

public sealed class SendTestTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Send Test Template API",
        "",
        "## User story",
        "As a user with the right permission, I can send test template.",
        "",
        "## Notes",
        "- Requires permission `notification-template:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/templates/{id:guid}/test", async (
            [FromRoute] Guid id,
            [FromBody] SendTestTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendTestTemplateCommand(
                id,
                request.Recipient,
                request.Language,
                request.Variables);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Templates (Admin)")
        .RequirePermissions(NotificationsPermissions.Template.Manage)
        .WithSummary("Notifications_SendTestTemplate")
        .WithDisplayName("Send Test Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

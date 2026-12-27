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
        "As a marketer, I send a template to one recipient to check it.",
        "",
        "## Notes",
        "- Requires permission `notification-service:templates:send-test`.",
        "- Route values: `id`.",
        "- `recipient` is an address valid for the template's channel. `language` and `variables` work as in preview.",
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
        .RequirePermissions(NotificationsPermissions.Template.SendTest)
        .WithSummary("Notifications_SendTestTemplate")
        .WithDisplayName("Send Test Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

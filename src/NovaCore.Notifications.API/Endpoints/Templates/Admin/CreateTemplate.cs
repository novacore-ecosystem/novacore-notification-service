using NovaCore.Notifications.Application.Features.Templates.Commands.CreateTemplate;
using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed record CreateTemplateRequest(
    string Code,
    string Name,
    ChannelType Channel,
    Guid? AppId,
    TemplateTranslationDto[] Translations);

public sealed class CreateTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Template API",
        "",
        "## User story",
        "As a marketer, I create a message template for a channel.",
        "",
        "## Notes",
        "- Requires permission `notification-service:templates:manage`.",
        "- `code` is unique per channel (409 when used). `translations` needs at least one language. `appId` is optional.",
        "",
        "## Values",
        "- `channel`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/templates", async (
            [FromBody] CreateTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTemplateCommand(
                request.Code,
                request.Name,
                request.Channel,
                request.AppId,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Templates (Admin)")
        .RequirePermissions(NotificationsPermissions.Template.Manage)
        .WithSummary("Notifications_CreateTemplate")
        .WithDisplayName("Create Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}

using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Application.Features.Templates.Queries.ListTemplates;

namespace NovaCore.Notifications.API.Endpoints.Templates.Admin;

public sealed class ListTemplatesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Templates API",
        "",
        "## User story",
        "As a marketer, I list templates by channel and app.",
        "",
        "## Notes",
        "- Requires permission `notification-service:templates:view`.",
        "- `page` starts at 1.",
        "",
        "## Values",
        "- `channel`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/templates", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<TemplateDto>>>();
    }
}

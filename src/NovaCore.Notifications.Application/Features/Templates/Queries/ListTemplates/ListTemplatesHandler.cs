using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.ListTemplates;

public sealed class ListTemplatesHandler(
    INotificationTemplateReadService templateReadService) : IQueryHandler<ListTemplatesQuery, PaginatedResult<TemplateDto>>
{
    public async Task<PaginatedResult<TemplateDto>> Handle(
        ListTemplatesQuery request,
        CancellationToken ct = default)
    {
        return await templateReadService.ListAsync(
            request.Channel,
            request.Page,
            request.PageSize,
            ct);
    }
}

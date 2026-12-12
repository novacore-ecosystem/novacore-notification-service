using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.ListTemplates;

public sealed record ListTemplatesQuery(
    ChannelType? Channel,
    int Page,
    int PageSize) : IQuery<PaginatedResult<TemplateDto>>;

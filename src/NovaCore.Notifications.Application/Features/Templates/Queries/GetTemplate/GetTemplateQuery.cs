using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.GetTemplate;

public sealed record GetTemplateQuery(Guid Id) : IQuery<TemplateDto>;

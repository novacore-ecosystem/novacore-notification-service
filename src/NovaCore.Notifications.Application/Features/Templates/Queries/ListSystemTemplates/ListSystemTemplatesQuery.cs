using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.ListSystemTemplates;

public sealed record ListSystemTemplatesQuery : IQuery<SystemTemplateDto[]>;

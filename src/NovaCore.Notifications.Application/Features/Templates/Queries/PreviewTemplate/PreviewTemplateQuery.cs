using NovaCore.Notifications.Application.Common.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.PreviewTemplate;

public sealed record PreviewTemplateQuery(
    Guid Id,
    string? Language,
    Dictionary<string, string>? Variables) : IQuery<TemplateText>;

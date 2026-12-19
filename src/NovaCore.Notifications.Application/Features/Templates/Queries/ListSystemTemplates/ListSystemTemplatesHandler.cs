using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.ListSystemTemplates;

public sealed class ListSystemTemplatesHandler : IQueryHandler<ListSystemTemplatesQuery, SystemTemplateDto[]>
{
    public Task<SystemTemplateDto[]> Handle(
        ListSystemTemplatesQuery request,
        CancellationToken ct = default)
    {
        var definitions = SystemTemplates.All
            .Select(SystemTemplateDto.From)
            .ToArray();

        return Task.FromResult(definitions);
    }
}

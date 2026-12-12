using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.GetTemplate;

public sealed class GetTemplateHandler(
    INotificationTemplateReadService templateReadService) : IQueryHandler<GetTemplateQuery, TemplateDto>
{
    public async Task<TemplateDto> Handle(
        GetTemplateQuery request,
        CancellationToken ct = default)
    {
        var template = await templateReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationTemplate), request.Id);

        return TemplateDto.From(template);
    }
}

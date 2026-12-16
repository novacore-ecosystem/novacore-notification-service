using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Queries.PreviewTemplate;

public sealed class PreviewTemplateHandler(
    INotificationTemplateReadService templateReadService) : IQueryHandler<PreviewTemplateQuery, TemplateText>
{
    public async Task<TemplateText> Handle(
        PreviewTemplateQuery request,
        CancellationToken ct = default)
    {
        var template = await templateReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationTemplate), request.Id);
        var translation = template.Translate(
            request.Language,
            TemplateResolver.FallbackLanguage);

        var source = new TemplateText(translation.Subject, translation.Body);

        return TemplateRenderer.Render(
            source,
            template.Channel,
            request.Variables ?? []);
    }
}

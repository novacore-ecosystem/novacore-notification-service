using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.UpdateTemplate;

public sealed class UpdateTemplateHandler(
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<UpdateTemplateCommand>
{
    public async Task Handle(
        UpdateTemplateCommand request,
        CancellationToken ct = default)
    {
        var translations = request.Translations
            .Select(x => x.ToTranslation())
            .ToList();
        await templateWriteService.UpdateContentAsync(
            request.Id,
            request.Name,
            translations,
            ct);
    }
}

using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.CreateTemplate;

public sealed class CreateTemplateHandler(
    INotificationTemplateReadService templateReadService,
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<CreateTemplateCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTemplateCommand request,
        CancellationToken ct = default)
    {
        var translations = request.Translations
            .Select(x => x.ToTranslation())
            .ToList();
        var template = NotificationTemplate.Create(
            request.Code,
            request.Name,
            request.Channel,
            request.AppId,
            translations);

        var exists = await templateReadService.ExistsAsync(
            template.Code,
            template.Channel,
            template.AppId,
            ct);
        if (exists)
            throw new ConflictException($"Template \"{template.Code}\" already exists for this channel.");

        await templateWriteService.AddAsync(template, ct);

        return template.Id;
    }
}

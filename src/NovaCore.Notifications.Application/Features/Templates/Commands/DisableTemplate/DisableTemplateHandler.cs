using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.DisableTemplate;

public sealed class DisableTemplateHandler(
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<DisableTemplateCommand>
{
    public async Task Handle(
        DisableTemplateCommand request,
        CancellationToken ct = default)
    {
        await templateWriteService.DisableAsync(request.Id, ct);
    }
}

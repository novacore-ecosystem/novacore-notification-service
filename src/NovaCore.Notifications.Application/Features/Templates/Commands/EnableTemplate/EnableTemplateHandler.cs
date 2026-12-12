using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.EnableTemplate;

public sealed class EnableTemplateHandler(
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<EnableTemplateCommand>
{
    public async Task Handle(
        EnableTemplateCommand request,
        CancellationToken ct = default)
    {
        await templateWriteService.EnableAsync(request.Id, ct);
    }
}

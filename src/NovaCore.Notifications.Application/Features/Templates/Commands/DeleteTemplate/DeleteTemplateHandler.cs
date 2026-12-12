using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.DeleteTemplate;

public sealed class DeleteTemplateHandler(
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<DeleteTemplateCommand>
{
    public async Task Handle(
        DeleteTemplateCommand request,
        CancellationToken ct = default)
    {
        await templateWriteService.DeleteAsync(request.Id, ct);
    }
}

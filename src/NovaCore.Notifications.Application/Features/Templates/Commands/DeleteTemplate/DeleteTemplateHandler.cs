using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.DeleteTemplate;

public sealed class DeleteTemplateHandler(
    INotificationTemplateReadService templateReadService,
    INotificationTemplateWriteService templateWriteService) : ICommandHandler<DeleteTemplateCommand>
{
    public async Task Handle(
        DeleteTemplateCommand request,
        CancellationToken ct = default)
    {
        var template = await templateReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationTemplate), request.Id);
        template.EnsureCanBeDeleted();

        await templateWriteService.DeleteAsync(request.Id, ct);
    }
}

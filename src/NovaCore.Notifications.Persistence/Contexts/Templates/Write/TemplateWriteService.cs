using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Persistence.Contexts.Templates.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Templates.Write;

public sealed class TemplateWriteService(
    ITemplateRepository repository,
    IUnitOfWork unitOfWork) : INotificationTemplateWriteService, IPersistenceService
{
    public async Task AddAsync(
        NotificationTemplate template,
        CancellationToken ct = default)
    {
        await repository.AddAsync(template, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateContentAsync(
        Guid id,
        string name,
        IEnumerable<NotificationTemplateTranslation> translations,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            template => template.Update(name, translations),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task EnableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            template => template.Enable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            template => template.Disable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.DeleteByIdAsync(id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

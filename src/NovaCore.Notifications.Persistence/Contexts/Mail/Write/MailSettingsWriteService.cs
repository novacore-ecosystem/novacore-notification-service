using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;
using NovaCore.Notifications.Domain.Mail;
using NovaCore.Notifications.Persistence.Contexts.Mail.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Mail.Write;

public sealed class MailSettingsWriteService(
    IMailSettingsRepository repository,
    IUnitOfWork unitOfWork) : IMailSettingsWriteService, IPersistenceService
{
    public async Task AddAsync(
        PlatformMailSettings settings,
        CancellationToken ct = default)
    {
        await repository.AddAsync(settings, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(
        Guid id,
        bool isEnabled,
        string senderEmail,
        string senderName,
        string? encryptedApiKey,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            settings => settings.Update(
                isEnabled,
                senderEmail,
                senderName,
                encryptedApiKey),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Persistence.Contexts.Channels.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Channels.Write;

public sealed class ChannelWriteService(
    IChannelRepository repository,
    IUnitOfWork unitOfWork) : INotificationChannelWriteService, IPersistenceService
{
    public async Task AddAsync(
        NotificationChannel channel,
        CancellationToken ct = default)
    {
        await repository.AddAsync(channel, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateSettingsAsync(
        Guid id,
        string displayName,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            channel => channel.Update(displayName, settings),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task EnableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            channel => channel.Enable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            channel => channel.Disable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

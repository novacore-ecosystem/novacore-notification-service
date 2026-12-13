using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;
using NovaCore.Notifications.Persistence.Contexts.Groups.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Groups.Write;

public sealed class GroupWriteService(
    IGroupRepository repository,
    IUnitOfWork unitOfWork) : INotificationGroupWriteService, IPersistenceService
{
    public async Task AddAsync(
        NotificationGroup group,
        CancellationToken ct = default)
    {
        await repository.AddAsync(group, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDefinitionAsync(
        Guid id,
        NotificationGroup change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            group => group.Update(
                change.Name,
                change.Description,
                change.AudienceType,
                change.UserIds,
                change.Roles),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task EnableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            group => group.Enable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            group => group.Disable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

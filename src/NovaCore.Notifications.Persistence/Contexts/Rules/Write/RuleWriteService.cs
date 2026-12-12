using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Persistence.Contexts.Rules.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Rules.Write;

public sealed class RuleWriteService(
    IRuleRepository repository,
    IUnitOfWork unitOfWork) : INotificationRuleWriteService, IPersistenceService
{
    public async Task AddAsync(
        NotificationRule rule,
        CancellationToken ct = default)
    {
        await repository.AddAsync(rule, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDefinitionAsync(
        Guid id,
        NotificationRule change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            rule => rule.Update(
                change.Name,
                change.Description,
                change.EventType,
                change.Targets),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task EnableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            rule => rule.Enable(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            rule => rule.Disable(),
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

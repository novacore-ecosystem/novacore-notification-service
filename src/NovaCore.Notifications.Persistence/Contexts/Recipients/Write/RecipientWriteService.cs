using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Persistence.Contexts.Recipients.Repositories;

namespace NovaCore.Notifications.Persistence.Contexts.Recipients.Write;

public sealed class RecipientWriteService(
    IRecipientRepository repository,
    IUnitOfWork unitOfWork) : IRecipientWriteService, IPersistenceService
{
    public async Task AddAsync(
        Recipient recipient,
        CancellationToken ct = default)
    {
        await repository.AddAsync(recipient, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateProfileAsync(
        Guid userId,
        string email,
        string? displayName,
        IEnumerable<string>? roles,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            userId,
            recipient => recipient.Update(
                email,
                displayName,
                roles),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;

public interface IRecipientWriteService
{
    /// <summary>
    /// Saves a new recipient.
    /// </summary>
    /// <param name="recipient">Recipient</param>
    Task AddAsync(
        Recipient recipient,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the contact data.
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="email">Email</param>
    /// <param name="displayName">Display name</param>
    /// <param name="roles">Roles</param>
    Task UpdateProfileAsync(
        Guid userId,
        string email,
        string? displayName,
        IEnumerable<string>? roles,
        CancellationToken ct = default);
}

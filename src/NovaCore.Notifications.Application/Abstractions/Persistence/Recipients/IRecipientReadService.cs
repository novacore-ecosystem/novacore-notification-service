using NovaCore.Notifications.Application.Features.Recipients.DTOs;
using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;

public interface IRecipientReadService
{
    /// <summary>
    /// Finds the contact data of a user.
    /// </summary>
    /// <param name="userId">User</param>
    /// <returns>The recipient, or null when unknown</returns>
    Task<Recipient?> FindAsync(
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the next recipients of a group, ordered by id.
    /// </summary>
    /// <param name="group">Group</param>
    /// <param name="afterId">Last id of the previous batch</param>
    /// <param name="batchSize">Batch size</param>
    /// <returns>A collection of recipients</returns>
    Task<IReadOnlyList<Recipient>> ListByGroupAsync(
        NotificationGroup group,
        Guid? afterId,
        int batchSize,
        CancellationToken ct = default);

    /// <summary>
    /// Searches recipients, ordered by email.
    /// </summary>
    /// <param name="search">Part of the email or the name</param>
    /// <param name="role">Role they hold</param>
    /// <param name="page">Page</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of recipients</returns>
    Task<PaginatedResult<RecipientDto>> ListAsync(
        string? search,
        string? role,
        int page,
        int pageSize,
        CancellationToken ct = default);
}

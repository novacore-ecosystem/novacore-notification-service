using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Features.Recipients.DTOs;
using NovaCore.Notifications.Domain.Groups.Enums;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Recipients.Read;

public sealed class RecipientReadService(NotificationDbContext context)
    : IRecipientReadService, IPersistenceService
{
    public async Task<Recipient?> FindAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await context.Recipients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, ct);
    }

    public async Task<IReadOnlyList<Recipient>> ListByGroupAsync(
        NotificationGroup group,
        Guid? afterId,
        int batchSize,
        CancellationToken ct = default)
    {
        var audience = InAudience(context.Recipients.AsNoTracking(), group);

        return await audience
            .Where(x => afterId == null || x.Id.CompareTo(afterId.Value) > 0)
            .OrderBy(x => x.Id)
            .Take(batchSize)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResult<RecipientDto>> ListAsync(
        string? search,
        string? role,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var matching = Matching(
            context.Recipients.AsNoTracking(),
            search,
            role);

        var recipients = await matching
            .OrderBy(x => x.Email)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
        var items = recipients.Items
            .Select(RecipientDto.From)
            .ToList();

        return PaginatedResult<RecipientDto>.Create(
            items,
            recipients.PageNumber,
            recipients.PageSize,
            recipients.TotalCount);
    }

    /// <summary>
    /// Narrows recipients to a search text and a role; a blank one is ignored
    /// </summary>
    /// <param name="query">Recipients</param>
    /// <param name="search">Part of the email or the name</param>
    /// <param name="role">Role they hold</param>
    /// <returns>The narrowed query</returns>
    public static IQueryable<Recipient> Matching(
        IQueryable<Recipient> query,
        string? search,
        string? role)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Email
                .ToLower()
                .Contains(term) || x.DisplayName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(x => x.Roles.Contains(role));

        return query;
    }

    /// <summary>
    /// Narrows recipients to the audience of a group
    /// </summary>
    /// <param name="query">Recipients</param>
    /// <param name="group">Group</param>
    /// <returns>The narrowed query</returns>
    private static IQueryable<Recipient> InAudience(
        IQueryable<Recipient> query,
        NotificationGroup group)
    {
        var roles = group.Roles;
        var userIds = group.UserIds;

        return group.AudienceType switch
        {
            AudienceType.Roles => query.Where(x => x.Roles.Any(role => roles.Contains(role))),
            AudienceType.SpecificUsers => query.Where(x => userIds.Contains(x.Id)),
            _ => query,
        };
    }
}

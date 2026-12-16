using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Templates.Read;

public sealed class TemplateReadService(NotificationDbContext context)
    : INotificationTemplateReadService, IPersistenceService
{
    public async Task<NotificationTemplate?> FindForRenderAsync(
        string code,
        ChannelType channel,
        Guid? appId,
        CancellationToken ct = default)
    {
        var normalized = code.ToLowerInvariant();

        return await context.Templates
            .AsNoTracking()
            .Where(x => x.Code == normalized && x.Channel == channel && x.IsEnabled)
            .Where(x => x.AppId == null || x.AppId == appId)
            .OrderByDescending(x => x.AppId != null)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<NotificationTemplate?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Templates
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> ExistsAsync(
        string code,
        ChannelType channel,
        Guid? appId,
        CancellationToken ct = default)
    {
        return await context.Templates
            .AnyAsync(
                x => x.Code == code && x.Channel == channel && x.AppId == appId,
                ct);
    }

    public async Task<PaginatedResult<TemplateDto>> ListAsync(
        ChannelType? channel,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var templates = await context.Templates
            .AsNoTracking()
            .Where(x => channel == null || x.Channel == channel)
            .OrderBy(x => x.Code)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
        var items = templates.Items
            .Select(TemplateDto.From)
            .ToList();

        return PaginatedResult<TemplateDto>.Create(
            items,
            templates.PageNumber,
            templates.PageSize,
            templates.TotalCount);
    }
}

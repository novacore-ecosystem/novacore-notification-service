using NovaCore.Notifications.Application.Features.Templates.DTOs;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

public interface INotificationTemplateReadService
{
    /// <summary>
    /// Finds the enabled template of a code, preferring the app's own.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="channel">Channel</param>
    /// <param name="appId">App</param>
    /// <returns>The template, or null when absent</returns>
    Task<NotificationTemplate?> FindForRenderAsync(
        string code,
        ChannelType channel,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Finds a template.
    /// </summary>
    /// <param name="id">Template id</param>
    /// <returns>The template, or null when absent</returns>
    Task<NotificationTemplate?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a template of the code, channel and app exists.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="channel">Channel</param>
    /// <param name="appId">App</param>
    /// <returns>True when it exists</returns>
    Task<bool> ExistsAsync(
        string code,
        ChannelType channel,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists templates by code.
    /// </summary>
    /// <param name="channel">Channel filter</param>
    /// <param name="page">Page</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of templates</returns>
    Task<PaginatedResult<TemplateDto>> ListAsync(
        ChannelType? channel,
        int page,
        int pageSize,
        CancellationToken ct = default);
}

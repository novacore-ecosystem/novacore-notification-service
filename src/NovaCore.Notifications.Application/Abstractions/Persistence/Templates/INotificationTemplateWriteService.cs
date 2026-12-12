using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Templates;

public interface INotificationTemplateWriteService
{
    /// <summary>
    /// Saves a new template.
    /// </summary>
    /// <param name="template">Template</param>
    Task AddAsync(
        NotificationTemplate template,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the name and translations.
    /// </summary>
    /// <param name="id">Template id</param>
    /// <param name="name">Name</param>
    /// <param name="translations">Text per language</param>
    Task UpdateContentAsync(
        Guid id,
        string name,
        IEnumerable<NotificationTemplateTranslation> translations,
        CancellationToken ct = default);

    /// <summary>
    /// Switches a template on.
    /// </summary>
    /// <param name="id">Template id</param>
    Task EnableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Switches a template off.
    /// </summary>
    /// <param name="id">Template id</param>
    Task DisableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a template.
    /// </summary>
    /// <param name="id">Template id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);
}

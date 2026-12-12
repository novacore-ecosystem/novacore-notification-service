using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.DTOs;

public sealed record TemplateTranslationDto(
    string LanguageCode,
    string Subject,
    string Body)
{
    /// <summary>
    /// Builds the domain translation.
    /// </summary>
    /// <returns>The translation</returns>
    public NotificationTemplateTranslation ToTranslation()
        => NotificationTemplateTranslation.Create(
            LanguageCode,
            Subject,
            Body);
}

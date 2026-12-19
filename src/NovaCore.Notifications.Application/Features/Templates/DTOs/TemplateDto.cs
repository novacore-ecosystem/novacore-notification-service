using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.DTOs;

public sealed record TemplateDto(
    Guid Id,
    string Code,
    string Name,
    ChannelType Channel,
    Guid? AppId,
    bool IsEnabled,
    bool IsSystem,
    TemplateTranslationDto[] Translations)
{
    /// <summary>
    /// Maps a template
    /// </summary>
    /// <param name="template">Template</param>
    /// <returns>The DTO</returns>
    public static TemplateDto From(NotificationTemplate template)
    {
        var translations = template.Translations
            .Select(ToDto);

        return new TemplateDto(
            template.Id,
            template.Code,
            template.Name,
            template.Channel,
            template.AppId,
            template.IsEnabled,
            template.IsSystem,
            [.. translations]);
    }

    /// <summary>
    /// Maps one translation
    /// </summary>
    /// <param name="translation">Translation</param>
    /// <returns>The DTO</returns>
    private static TemplateTranslationDto ToDto(
        NotificationTemplateTranslation translation)
        => new(
            translation.LanguageCode,
            translation.Subject,
            translation.Body);
}

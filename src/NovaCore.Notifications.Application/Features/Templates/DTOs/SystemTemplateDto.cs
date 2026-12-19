using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.ValueObjects;

namespace NovaCore.Notifications.Application.Features.Templates.DTOs;

public sealed record SystemTemplateDto(
    string Code,
    ChannelType Channel,
    string EventType,
    string Description,
    TemplateVariable[] Variables,
    TemplateTranslationDto[] Defaults)
{
    public static SystemTemplateDto From(SystemTemplate definition)
    {
        var defaults = definition.Texts
            .Select(ToDto);
        return new SystemTemplateDto(
            definition.Code,
            definition.Channel,
            definition.EventType,
            definition.Description,
            [.. definition.Variables],
            [.. defaults]);
    }

    private static TemplateTranslationDto ToDto(SystemTemplateText text)
        => new(
            text.LanguageCode,
            text.Subject,
            text.Body);
}

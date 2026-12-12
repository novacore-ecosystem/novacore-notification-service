using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.CreateTemplate;

public sealed record CreateTemplateCommand(
    string Code,
    string Name,
    ChannelType Channel,
    Guid? AppId,
    TemplateTranslationDto[] Translations) : ICommand<Guid>;

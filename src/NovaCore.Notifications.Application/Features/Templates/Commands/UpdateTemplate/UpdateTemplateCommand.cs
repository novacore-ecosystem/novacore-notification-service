using NovaCore.Notifications.Application.Features.Templates.DTOs;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.UpdateTemplate;

public sealed record UpdateTemplateCommand(
    Guid Id,
    string Name,
    TemplateTranslationDto[] Translations) : ICommand;

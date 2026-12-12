using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.CreateTemplate;

public sealed class CreateTemplateValidator : AbstractValidator<CreateTemplateCommand>
{
    public CreateTemplateValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(NotificationTemplate.MaxCodeLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(NotificationTemplate.MaxNameLength);

        RuleFor(x => x.Channel)
            .IsInEnum();

        RuleFor(x => x.Translations)
            .NotEmpty();
    }
}

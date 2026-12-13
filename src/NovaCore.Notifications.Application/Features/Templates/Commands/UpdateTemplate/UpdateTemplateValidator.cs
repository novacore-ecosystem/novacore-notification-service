using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.UpdateTemplate;

public sealed class UpdateTemplateValidator : AbstractValidator<UpdateTemplateCommand>
{
    public UpdateTemplateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(NotificationTemplate.MaxNameLength);
        RuleFor(x => x.Translations)
            .NotEmpty();
    }
}

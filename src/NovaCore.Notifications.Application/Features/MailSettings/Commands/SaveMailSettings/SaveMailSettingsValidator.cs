using System.Net.Mail;
using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SaveMailSettings;

public sealed class SaveMailSettingsValidator : AbstractValidator<SaveMailSettingsCommand>
{
    public SaveMailSettingsValidator()
    {
        RuleFor(x => x.SenderEmail)
            .NotNull()
            .MaximumLength(PlatformMailSettings.MaxSenderEmailLength)
            .Must(IsEmptyOrAddress)
            .WithMessage("senderEmail is not an email address.");
        RuleFor(x => x.SenderName)
            .NotNull()
            .MaximumLength(PlatformMailSettings.MaxSenderNameLength);
        RuleFor(x => x.ApiKey)
            .MaximumLength(200);
    }

    private static bool IsEmptyOrAddress(string? value)
        => string.IsNullOrWhiteSpace(value) || MailAddress.TryCreate(value, out _);
}

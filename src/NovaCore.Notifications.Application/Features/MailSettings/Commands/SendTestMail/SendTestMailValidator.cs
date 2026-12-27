using System.Net.Mail;

namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SendTestMail;

public sealed class SendTestMailValidator : AbstractValidator<SendTestMailCommand>
{
    public SendTestMailValidator()
    {
        RuleFor(x => x.To)
            .NotEmpty()
            .Must(IsAddress)
            .WithMessage("to is not an email address.");
    }

    private static bool IsAddress(string? value)
        => MailAddress.TryCreate(value, out _);
}

using System.Net.Mail;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

public sealed class SaveChannelValidator : AbstractValidator<SaveChannelCommand>
{
    public SaveChannelValidator()
    {
        RuleFor(x => x.ChannelType)
            .Must(CanBeConfigured)
            .WithMessage("Only Email, Telegram and SignalR can be configured.");
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(NotificationChannel.MaxDisplayNameLength);
        RuleFor(x => x.Settings)
            .NotNull();
        RuleFor(x => x.Settings)
            .Must(HasBotToken)
            .When(x => x.ChannelType == ChannelType.Telegram && x.Settings is not null)
            .WithMessage("A Telegram channel needs the botToken setting.");
        RuleFor(x => x.Settings)
            .Must(HasValidSender)
            .When(x => x.ChannelType == ChannelType.Email && x.Settings is not null)
            .WithMessage("senderEmail is not an email address.");
    }

    private static bool CanBeConfigured(ChannelType channelType)
        => channelType is ChannelType.Email or ChannelType.Telegram or ChannelType.SignalR;

    private static bool HasBotToken(Dictionary<string, string> settings)
        => !string.IsNullOrWhiteSpace(settings.GetValueOrDefault("botToken"));

    private static bool HasValidSender(Dictionary<string, string> settings)
    {
        var sender = settings.GetValueOrDefault("senderEmail");

        return string.IsNullOrWhiteSpace(sender) || MailAddress.TryCreate(
            sender,
            out _);
    }
}

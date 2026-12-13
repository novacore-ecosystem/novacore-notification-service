namespace NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationLink;

public sealed record SendVerificationLinkCommand(
    string Email,
    string VerificationLink,
    string RequestId,
    Guid? AppId = null) : ICommand;

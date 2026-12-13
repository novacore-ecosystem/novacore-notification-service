namespace NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationCode;

public sealed record SendVerificationCodeCommand(
    string Email,
    string Code,
    int ExpiresInMinutes,
    string RequestId,
    Guid? AppId = null) : ICommand;

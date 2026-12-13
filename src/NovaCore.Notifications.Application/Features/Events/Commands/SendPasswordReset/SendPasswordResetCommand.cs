namespace NovaCore.Notifications.Application.Features.Events.Commands.SendPasswordReset;

public sealed record SendPasswordResetCommand(
    string Email,
    string ResetLink,
    int ExpiresInMinutes,
    string RequestId,
    Guid? AppId = null) : ICommand;

namespace NovaCore.Notifications.Application.Features.Events.Commands.RegisterRecipient;

public sealed record RegisterRecipientCommand(
    Guid UserId,
    string Email,
    string? DisplayName,
    string[]? Roles,
    bool Welcome) : ICommand;

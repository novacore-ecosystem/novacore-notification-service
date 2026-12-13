namespace NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;

public sealed record InitializeTenantAppCommand(
    Guid AppId,
    string AppCode) : ICommand;

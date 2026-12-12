namespace NovaCore.Notifications.Application.Features.Events.Commands.ApplyTenantVersion;

public sealed record ApplyTenantVersionCommand(
    Guid TenantId,
    int Version) : ICommand;

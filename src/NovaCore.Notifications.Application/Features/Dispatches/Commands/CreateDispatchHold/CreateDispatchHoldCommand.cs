namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CreateDispatchHold;

public sealed record CreateDispatchHoldCommand(
    Guid? TenantId,
    Guid? AppId,
    ChannelType? Channel,
    string? ReferenceType,
    string Reason) : ICommand<Guid>;

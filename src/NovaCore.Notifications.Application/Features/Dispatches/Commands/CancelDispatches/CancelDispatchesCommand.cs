using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;

public sealed record CancelDispatchesCommand(
    DispatchFilter Filter) : ICommand<long>;

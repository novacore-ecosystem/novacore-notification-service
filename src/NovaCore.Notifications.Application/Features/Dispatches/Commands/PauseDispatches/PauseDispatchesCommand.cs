using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.PauseDispatches;

public sealed record PauseDispatchesCommand(
    DispatchFilter Filter,
    string Reason) : ICommand<long>;

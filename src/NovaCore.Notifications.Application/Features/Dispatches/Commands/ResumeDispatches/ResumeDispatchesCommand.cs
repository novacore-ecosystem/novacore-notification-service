using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.ResumeDispatches;

public sealed record ResumeDispatchesCommand(
    DispatchFilter Filter) : ICommand<long>;

using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.SendDispatchNow;

public sealed record SendDispatchNowCommand(
    Guid Id) : ICommand<DispatchListItemDto>;

using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchSummaryDto(
    DispatchStatus Status,
    ChannelType Channel,
    long Count);

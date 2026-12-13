using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatchHolds;

public sealed record ListDispatchHoldsQuery : IQuery<DispatchHoldDto[]>;

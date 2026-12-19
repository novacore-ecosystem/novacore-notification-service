using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatchSummary;

public sealed record GetDispatchSummaryQuery(
    DispatchFilter Filter) : IQuery<DispatchSummaryDto[]>;

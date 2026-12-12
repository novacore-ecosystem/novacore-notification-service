using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatch;

public sealed record GetDispatchQuery(Guid Id) : IQuery<DispatchListItemDto>;

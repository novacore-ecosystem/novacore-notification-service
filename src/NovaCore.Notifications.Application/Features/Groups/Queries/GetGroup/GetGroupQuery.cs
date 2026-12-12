using NovaCore.Notifications.Application.Features.Groups.DTOs;

namespace NovaCore.Notifications.Application.Features.Groups.Queries.GetGroup;

public sealed record GetGroupQuery(Guid Id) : IQuery<GroupDto>;

using MediatR;

namespace NovaCore.Notifications.Infrastructure.Messaging;

public sealed record EventPlan(
    Guid? TenantId,
    params IBaseRequest[] Commands);

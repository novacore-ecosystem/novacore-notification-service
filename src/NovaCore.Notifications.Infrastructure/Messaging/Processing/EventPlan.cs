using MediatR;

namespace NovaCore.Notifications.Infrastructure.Messaging.Processing;

public sealed record EventPlan(
    Guid? TenantId,
    params IBaseRequest[] Commands);

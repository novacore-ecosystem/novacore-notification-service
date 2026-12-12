using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Application.Common;

namespace NovaCore.Notifications.Application.Features.Events.Commands.NotifyNewOrder;

public sealed class NotifyNewOrderHandler(
    IRealtimeNotifier realtimeNotifier) : ICommandHandler<NotifyNewOrderCommand>
{
    public async Task Handle(
        NotifyNewOrderCommand request,
        CancellationToken ct = default)
    {
        var payload = new
        {
            request.OrderId,
            request.CustomerId,
            request.TotalAmount,
        };
        await realtimeNotifier.ToRoleAsync(
            SystemRoles.SystemAdmin,
            "OrderCreated",
            payload,
            ct);
    }
}

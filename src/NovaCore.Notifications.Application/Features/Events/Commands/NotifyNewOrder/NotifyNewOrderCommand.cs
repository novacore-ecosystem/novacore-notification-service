namespace NovaCore.Notifications.Application.Features.Events.Commands.NotifyNewOrder;

public sealed record NotifyNewOrderCommand(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount) : ICommand;

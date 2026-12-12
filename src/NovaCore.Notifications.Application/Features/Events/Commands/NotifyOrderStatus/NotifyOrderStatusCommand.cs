namespace NovaCore.Notifications.Application.Features.Events.Commands.NotifyOrderStatus;

public sealed record NotifyOrderStatusCommand(
    Guid OrderId,
    Guid CustomerId,
    string Status,
    string TemplateCode,
    string? Reason,
    decimal? TotalAmount) : ICommand;

using System.Globalization;

using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Features.Events.Commands.NotifyOrderStatus;

public sealed class NotifyOrderStatusHandler(
    ITemplateResolver templateResolver,
    INotificationCenter notificationCenter,
    IRealtimeNotifier realtimeNotifier) : ICommandHandler<NotifyOrderStatusCommand>
{
    public async Task Handle(
        NotifyOrderStatusCommand request,
        CancellationToken ct = default)
    {
        var query = new TemplateQuery
        {
            Code = request.TemplateCode,
            Channel = ChannelType.InApp,
        };
        var variables = new Dictionary<string, string>
        {
            ["orderId"] = request.OrderId.ToString(),
            ["reason"] = request.Reason ?? string.Empty,
            ["totalAmount"] = request.TotalAmount?.ToString(
                "N2",
                CultureInfo.InvariantCulture) ?? string.Empty,
        };
        var text = await templateResolver.RenderAsync(
            query,
            variables,
            ct)
            ?? throw new NotFoundException(nameof(SystemTemplates), query.Code);

        var content = new UserNotificationContent
        {
            Category = "Order",
            Type = request.TemplateCode,
            Title = text.Subject,
            Body = text.Body,
        };
        await notificationCenter.NotifyAsync(
            request.CustomerId,
            content,
            ct);

        var payload = new
        {
            request.OrderId,
            request.Status,
            request.Reason,
            request.TotalAmount,
        };
        await realtimeNotifier.ToUserAsync(
            request.CustomerId,
            "OrderStatusUpdated",
            payload,
            ct);
    }
}

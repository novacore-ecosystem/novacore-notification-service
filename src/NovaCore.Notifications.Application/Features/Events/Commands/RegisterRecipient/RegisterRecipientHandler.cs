using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Recipients;
using NovaCore.Notifications.Domain.Templates.Constants;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Features.Events.Commands.RegisterRecipient;

public sealed class RegisterRecipientHandler(
    IRecipientReadService recipientReadService,
    IRecipientWriteService recipientWriteService,
    ITemplateResolver templateResolver,
    INotificationCenter notificationCenter) : ICommandHandler<RegisterRecipientCommand>
{
    public async Task Handle(
        RegisterRecipientCommand request,
        CancellationToken ct = default)
    {
        var existing = await recipientReadService.FindAsync(request.UserId, ct);
        if (existing is null)
        {
            var recipient = Recipient.Create(
                request.UserId,
                request.Email,
                request.DisplayName,
                request.Roles);
            await recipientWriteService.AddAsync(recipient, ct);
        }
        else
        {
            await recipientWriteService.UpdateProfileAsync(
                request.UserId,
                request.Email,
                request.DisplayName,
                request.Roles,
                ct);
        }

        if (!request.Welcome) return;

        var query = new TemplateQuery
        {
            Code = SystemTemplates.Welcome,
            Channel = ChannelType.InApp,
        };
        var variables = new Dictionary<string, string>
        {
            ["displayName"] = request.DisplayName ?? request.Email,
        };
        var text = await templateResolver.RenderAsync(
            query,
            variables,
            ct)
            ?? throw new NotFoundException(nameof(SystemTemplates), query.Code);

        var content = new UserNotificationContent
        {
            Category = "Account",
            Type = SystemTemplates.Welcome,
            Title = text.Subject,
            Body = text.Body,
        };
        await notificationCenter.NotifyAsync(
            request.UserId,
            content,
            ct);
    }
}

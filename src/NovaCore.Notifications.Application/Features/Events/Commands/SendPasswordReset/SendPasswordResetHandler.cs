using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;

namespace NovaCore.Notifications.Application.Features.Events.Commands.SendPasswordReset;

public sealed class SendPasswordResetHandler(
    ITemplateResolver templateResolver,
    INotificationDispatcher dispatcher) : ICommandHandler<SendPasswordResetCommand>
{
    public async Task Handle(
        SendPasswordResetCommand request,
        CancellationToken ct = default)
    {
        var query = new TemplateQuery
        {
            Code = SystemTemplates.PasswordReset,
            Channel = ChannelType.Email,
            AppId = request.AppId,
        };
        var variables = new Dictionary<string, string>
        {
            ["resetLink"] = request.ResetLink,
            ["expiresInMinutes"] = request.ExpiresInMinutes.ToString(),
        };
        var text = await templateResolver.RenderAsync(
            query,
            variables,
            ct)
            ?? throw new NotFoundException(nameof(SystemTemplates), query.Code);

        var dispatch = new DispatchRequest
        {
            Channel = ChannelType.Email,
            AppId = request.AppId,
            Recipient = request.Email,
            Subject = text.Subject,
            Body = text.Body,
            ReferenceType = SystemTemplates.PasswordReset,
            ReferenceId = request.RequestId,
            DedupKey = $"{SystemTemplates.PasswordReset}:{request.RequestId}",
            IsSensitive = true,
        };
        await dispatcher.DispatchAsync(dispatch, ct);
    }
}

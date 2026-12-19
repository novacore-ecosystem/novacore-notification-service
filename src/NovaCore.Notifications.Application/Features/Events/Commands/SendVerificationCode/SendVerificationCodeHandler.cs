using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;

namespace NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationCode;

public sealed class SendVerificationCodeHandler(
    ITemplateResolver templateResolver,
    INotificationDispatcher dispatcher) : ICommandHandler<SendVerificationCodeCommand>
{
    public async Task Handle(
        SendVerificationCodeCommand request,
        CancellationToken ct = default)
    {
        var query = new TemplateQuery
        {
            Code = SystemTemplates.EmailVerificationCode,
            Channel = ChannelType.Email,
            AppId = request.AppId,
        };
        var variables = new Dictionary<string, string>
        {
            ["code"] = request.Code,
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
            ReferenceType = SystemTemplates.EmailVerificationCode,
            ReferenceId = request.RequestId,
            DedupKey = $"{SystemTemplates.EmailVerificationCode}:{request.RequestId}",
            IsSensitive = true,
        };
        await dispatcher.DispatchAsync(dispatch, ct);
    }
}

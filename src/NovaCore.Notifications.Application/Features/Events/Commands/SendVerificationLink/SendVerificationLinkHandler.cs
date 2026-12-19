using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;

namespace NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationLink;

public sealed class SendVerificationLinkHandler(
    ITemplateResolver templateResolver,
    INotificationDispatcher dispatcher) : ICommandHandler<SendVerificationLinkCommand>
{
    public async Task Handle(
        SendVerificationLinkCommand request,
        CancellationToken ct = default)
    {
        var query = new TemplateQuery
        {
            Code = SystemTemplates.EmailVerificationLink,
            Channel = ChannelType.Email,
            AppId = request.AppId,
        };
        var variables = new Dictionary<string, string>
        {
            ["verificationLink"] = request.VerificationLink,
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
            ReferenceType = SystemTemplates.EmailVerificationLink,
            ReferenceId = request.RequestId,
            DedupKey = $"{SystemTemplates.EmailVerificationLink}:{request.RequestId}",
            IsSensitive = true,
        };
        await dispatcher.DispatchAsync(dispatch, ct);
    }
}

using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Templates.Commands.SendTestTemplate;

public sealed class SendTestTemplateHandler(
    INotificationTemplateReadService templateReadService,
    INotificationDispatcher dispatcher) : ICommandHandler<SendTestTemplateCommand>
{
    public async Task Handle(
        SendTestTemplateCommand request,
        CancellationToken ct = default)
    {
        var template = await templateReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationTemplate), request.Id);
        var translation = template.Translate(
            request.Language,
            TemplateResolver.FallbackLanguage);

        var source = new TemplateText(translation.Subject, translation.Body);
        var text = TemplateRenderer.Render(
            source,
            template.Channel,
            request.Variables ?? []);

        var dispatch = new DispatchRequest
        {
            Channel = template.Channel,
            AppId = template.AppId,
            Recipient = request.Recipient,
            Subject = text.Subject,
            Body = text.Body,
            ReferenceType = "TemplateTest",
            ReferenceId = template.Id.ToString(),
        };
        await dispatcher.DispatchAsync(dispatch, ct);
    }
}

using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class InitializeTenantAppHandlerTests
{
    private readonly INotificationTemplateReadService _templates = Substitute.For<INotificationTemplateReadService>();
    private readonly INotificationTemplateWriteService _templateWrites = Substitute.For<INotificationTemplateWriteService>();
    private readonly INotificationChannelReadService _channels = Substitute.For<INotificationChannelReadService>();
    private readonly INotificationChannelWriteService _channelWrites = Substitute.For<INotificationChannelWriteService>();
    private readonly Guid _appId = Guid.CreateVersion7();
    private static readonly int _mailTemplates = SystemTemplates.All.Count(x => x.Channel == ChannelType.Email);

    [Fact]
    public async Task Handle_NothingYet_CreatesTenantAndAppTemplatesAndTheDefaultChannel()
    {
        await Sut().Handle(new InitializeTenantAppCommand(_appId, "shop"));

        await _templateWrites.Received(SystemTemplates.All.Count).AddAsync(
            Arg.Is<NotificationTemplate>(x => x!.AppId == null && x.IsSystem),
            Arg.Any<CancellationToken>());
        await _templateWrites.Received(_mailTemplates).AddAsync(
            Arg.Is<NotificationTemplate>(x => x!.AppId == _appId && x.IsSystem && x.Translations.Count == 2),
            Arg.Any<CancellationToken>());
        await _channelWrites.Received(1).AddAsync(
            Arg.Is<NotificationChannel>(x => x!.AppId == null && x.ChannelType == ChannelType.Email),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AlreadyPrepared_AddsNothing()
    {
        _templates
            .ExistsAsync(
                default!,
                default,
                default,
                default)
            .ReturnsForAnyArgs(true);
        var channel = NotificationChannel.Create(
            ChannelType.Email,
            null,
            "Email",
            new Dictionary<string, string>());
        _channels
            .FindAsync(
                ChannelType.Email,
                null,
                Arg.Any<CancellationToken>())
            .Returns(channel);

        await Sut().Handle(new InitializeTenantAppCommand(_appId, "shop"));

        await _templateWrites
            .DidNotReceiveWithAnyArgs()
            .AddAsync(default!, default);
        await _channelWrites
            .DidNotReceiveWithAnyArgs()
            .AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_TenantEditedItsTemplate_TheAppStartsFromIt()
    {
        var translation = NotificationTemplateTranslation.Create(
            "en",
            "Edited by the tenant",
            "Code {{code}}");
        var edited = NotificationTemplate.Create(
            SystemTemplates.EmailVerificationCode,
            "Code",
            ChannelType.Email,
            null,
            [translation]);
        _templates
            .FindForRenderAsync(
                SystemTemplates.EmailVerificationCode,
                ChannelType.Email,
                null,
                Arg.Any<CancellationToken>())
            .Returns(edited);

        await Sut().Handle(new InitializeTenantAppCommand(_appId, "shop"));

        await _templateWrites.Received(1).AddAsync(
            Arg.Is<NotificationTemplate>(x => x!.AppId == _appId && x.Translations[0].Subject == "Edited by the tenant"),
            Arg.Any<CancellationToken>());
    }

    private InitializeTenantAppHandler Sut()
        => new(
            new SystemTemplateProvisioner(_templates, _templateWrites),
            _templates,
            _templateWrites,
            _channels,
            _channelWrites);
}

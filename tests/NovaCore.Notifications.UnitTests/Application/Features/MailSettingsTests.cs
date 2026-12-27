using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;
using NovaCore.Notifications.Application.Features.MailSettings.Commands.SaveMailSettings;
using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class MailSettingsTests
{
    private readonly IMailSettingsReadService _readService =
        Substitute.For<IMailSettingsReadService>();
    private readonly IMailSettingsWriteService _writeService =
        Substitute.For<IMailSettingsWriteService>();
    private readonly ISecretProtector _protector =
        Substitute.For<ISecretProtector>();

    [Fact]
    public async Task Save_FirstTime_StoresTheKeyEncrypted()
    {
        _protector.Protect("re_key").Returns("k1.cipher");
        var command = new SaveMailSettingsCommand(
            true,
            "no-reply@nova.test",
            "Nova",
            "re_key");

        await Handler().Handle(command);

        await _writeService.Received(1).AddAsync(
            Arg.Is<PlatformMailSettings>(x => x!.EncryptedApiKey == "k1.cipher"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Save_WithoutKey_KeepsTheStoredOne()
    {
        var settings = PlatformMailSettings.Create();
        settings.Update(
            false,
            "a@nova.test",
            "Nova",
            "k1.cipher");

        settings.Update(
            true,
            "b@nova.test",
            "Nova",
            null);

        settings.EncryptedApiKey.ShouldBe("k1.cipher");
    }

    [Fact]
    public async Task Save_SwitchedOnWithoutKey_IsRefused()
    {
        var command = new SaveMailSettingsCommand(
            true,
            "a@nova.test",
            "Nova",
            null);

        var save = () => Handler().Handle(command);

        await save.ShouldThrowAsync<DomainException>();
    }

    private SaveMailSettingsHandler Handler()
        => new(
            _readService,
            _writeService,
            _protector);
}

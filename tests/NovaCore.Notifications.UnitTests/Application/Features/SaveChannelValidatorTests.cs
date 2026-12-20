using NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class SaveChannelValidatorTests
{
    private readonly SaveChannelValidator _validator = new();

    [Theory]
    [InlineData(ChannelType.InApp)]
    public void Validate_ChannelWithoutSender_Fails(ChannelType channelType)
    {
        var command = Command(channelType, []);

        _validator.Validate(command).IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("token", true)]
    public void Validate_Zalo_NeedsAnAccessToken(
        string token,
        bool isValid)
    {
        var command = Command(
            ChannelType.Zalo,
            new()
            {
                ["accessToken"] = token,
            });

        _validator.Validate(command).IsValid.ShouldBe(isValid);
    }

    [Fact]
    public void Validate_TelegramWithoutBotToken_Fails()
    {
        var command = Command(ChannelType.Telegram, []);

        _validator.Validate(command).IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("not-an-address", false)]
    [InlineData("shop@acme.test", true)]
    [InlineData("", true)]
    public void Validate_EmailSender_MustBeAnAddressWhenGiven(
        string sender,
        bool isValid)
    {
        var command = Command(
            ChannelType.Email,
            new()
            {
                ["senderEmail"] = sender,
            });

        _validator.Validate(command).IsValid.ShouldBe(isValid);
    }

    [Fact]
    public void Validate_MissingSettings_Fails()
    {
        var command = Command(ChannelType.Email, null!);

        _validator.Validate(command).IsValid.ShouldBeFalse();
    }

    private static SaveChannelCommand Command(
        ChannelType channelType,
        Dictionary<string, string> settings)
        => new(
            channelType,
            null,
            "Name",
            settings);
}

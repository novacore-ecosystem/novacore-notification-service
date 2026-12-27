using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Notifications.Domain.Mail;

public sealed class PlatformMailSettings : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest sender address</summary>
    public const int MaxSenderEmailLength = 254;
    /// <summary>Longest sender name</summary>
    public const int MaxSenderNameLength = 100;

    /// <summary>Whether email is really sent</summary>
    public bool IsEnabled { get; private set; }
    /// <summary>Default sender address</summary>
    public string SenderEmail { get; private set; } = string.Empty;
    /// <summary>Default sender name</summary>
    public string SenderName { get; private set; } = string.Empty;
    /// <summary>Provider key, encrypted</summary>
    [AuditIgnore]
    public string EncryptedApiKey { get; private set; } = string.Empty;

    private PlatformMailSettings()
    {
    }

    #region Delivery

    // How the platform sends email

    /// <summary>
    /// Creates the settings, switched off
    /// </summary>
    /// <returns>The settings</returns>
    public static PlatformMailSettings Create()
        => new()
        {
            Id = Guid.CreateVersion7(),
        };

    /// <summary>
    /// Replaces the delivery settings
    /// </summary>
    /// <param name="isEnabled">Is enabled</param>
    /// <param name="senderEmail">Sender address</param>
    /// <param name="senderName">Sender name</param>
    /// <param name="encryptedApiKey">New key, or null to keep the stored one</param>
    public void Update(
        bool isEnabled,
        string senderEmail,
        string senderName,
        string? encryptedApiKey)
    {
        var apiKey = encryptedApiKey ?? EncryptedApiKey;
        var isIncomplete = isEnabled
            && (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(senderEmail));
        if (isIncomplete)
            throw ExceptionFactory.InvalidState("Sending needs a provider key and a sender address.");

        IsEnabled = isEnabled;
        SenderEmail = senderEmail.Trim();
        SenderName = senderName.Trim();
        EncryptedApiKey = apiKey;
    }

    #endregion
}

namespace NovaCore.Notifications.Infrastructure.Messaging.Configuration;

public sealed class MessagingSourceSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Messaging:Sources";

    /// <summary>Topic prefix of the account service.</summary>
    public string Account { get; set; } = "account-service";
    /// <summary>Topic prefix of the tenant service.</summary>
    public string Tenancy { get; set; } = "tenancy-service";
    /// <summary>Topic prefix of the order service.</summary>
    public string Order { get; set; } = "order-service";
}

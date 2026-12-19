namespace NovaCore.Notifications.Domain.Recipients;

public sealed class Recipient : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest email address</summary>
    public const int MaxEmailLength = 320;

    /// <summary>Email address</summary>
    public string Email { get; private set; } = string.Empty;
    /// <summary>Name used in messages</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Preferred language</summary>
    public string? Language { get; private set; }
    /// <summary>Roles the user holds</summary>
    public List<string> Roles { get; private set; } = [];

    private Recipient()
    {
    }

    #region Profile

    // How to reach and address a user

    /// <summary>
    /// Creates the contact entry of a user
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="email">Email</param>
    /// <param name="displayName">Display name</param>
    /// <param name="roles">Roles</param>
    /// <returns>The recipient</returns>
    public static Recipient Create(
        Guid userId,
        string email,
        string? displayName,
        IEnumerable<string>? roles)
    {
        if (userId == Guid.Empty)
            throw ExceptionFactory.RequiredField("A recipient needs a user id.");

        var recipient = new Recipient
        {
            Id = userId,
        };
        recipient.Update(
            email,
            displayName,
            roles);

        return recipient;
    }

    /// <summary>
    /// Replaces the contact data; a missing name or roles keep the current ones
    /// </summary>
    /// <param name="email">Email</param>
    /// <param name="displayName">Display name</param>
    /// <param name="roles">Roles</param>
    public void Update(
        string email,
        string? displayName,
        IEnumerable<string>? roles)
    {
        Email = Guard.Required(
            email,
            MaxEmailLength,
            "Email");
        DisplayName = displayName?.Trim() ?? DisplayName;
        Roles = [.. roles ?? Roles];
    }

    #endregion
}

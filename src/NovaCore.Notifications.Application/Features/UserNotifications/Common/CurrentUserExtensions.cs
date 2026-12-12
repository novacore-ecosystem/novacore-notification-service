namespace NovaCore.Notifications.Application.Features.UserNotifications.Common;

internal static class CurrentUserExtensions
{
    /// <summary>
    /// Gets the signed in user.
    /// </summary>
    /// <param name="currentUser">Current user service</param>
    /// <returns>The user id</returns>
    internal static Guid RequireUserId(this ICurrentUserService currentUser)
        => currentUser.GetUserId()
            ?? throw new ForbiddenException("A signed in user is required.");
}

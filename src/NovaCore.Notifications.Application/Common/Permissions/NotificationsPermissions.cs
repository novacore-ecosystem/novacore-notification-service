namespace NovaCore.Notifications.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class NotificationsPermissions
{
    public static class Template
    {
        /// <summary>Read templates.</summary>
        public const string View = "notification-template:view";
        /// <summary>Change templates and send tests.</summary>
        public const string Manage = "notification-template:manage";
    }

    public static class Channel
    {
        /// <summary>Read channel settings.</summary>
        public const string View = "notification-channel:view";
        /// <summary>Change channel settings.</summary>
        public const string Manage = "notification-channel:manage";
    }

    public static class Group
    {
        /// <summary>Read groups.</summary>
        public const string View = "notification-group:view";
        /// <summary>Change groups.</summary>
        public const string Manage = "notification-group:manage";
    }

    public static class Rule
    {
        /// <summary>Read rules.</summary>
        public const string View = "notification-rule:view";
        /// <summary>Change rules.</summary>
        public const string Manage = "notification-rule:manage";
    }

    public static class Campaign
    {
        /// <summary>Read campaigns.</summary>
        public const string View = "notification-campaign:view";
        /// <summary>Change and run campaigns.</summary>
        public const string Manage = "notification-campaign:manage";
    }

    public static class Dispatch
    {
        /// <summary>Read the delivery journal.</summary>
        public const string View = "notification-dispatch:view";
        /// <summary>Retry given up deliveries.</summary>
        public const string Retry = "notification-dispatch:retry";
        /// <summary>Pause, resume, cancel, send at once and hold deliveries.</summary>
        public const string Manage = "notification-dispatch:manage";
    }

    public static class UserNotification
    {
        /// <summary>Read notifications of any user.</summary>
        public const string View = "user-notification:view";
        /// <summary>Create notifications for users.</summary>
        public const string Manage = "user-notification:manage";
    }
}

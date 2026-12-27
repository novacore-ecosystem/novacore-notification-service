namespace NovaCore.Notifications.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class NotificationsPermissions
{
    public static class Template
    {
        /// <summary>Read templates</summary>
        public const string View = "notification-service:templates:view";
        /// <summary>Change templates and send tests</summary>
        public const string Manage = "notification-service:templates:manage";
    }

    public static class Channel
    {
        /// <summary>Read channel settings</summary>
        public const string View = "notification-service:channels:view";
        /// <summary>Change channel settings</summary>
        public const string Manage = "notification-service:channels:manage";
    }

    public static class MailSettings
    {
        /// <summary>Read the mail delivery of the platform</summary>
        public const string View = "notification-service:mail-settings:view";
        /// <summary>Change the mail delivery of the platform</summary>
        public const string Manage = "notification-service:mail-settings:manage";
    }

    public static class Group
    {
        /// <summary>Read groups</summary>
        public const string View = "notification-service:groups:view";
        /// <summary>Change groups</summary>
        public const string Manage = "notification-service:groups:manage";
    }

    public static class Rule
    {
        /// <summary>Read rules</summary>
        public const string View = "notification-service:rules:view";
        /// <summary>Change rules</summary>
        public const string Manage = "notification-service:rules:manage";
    }

    public static class Campaign
    {
        /// <summary>Read campaigns</summary>
        public const string View = "notification-service:campaigns:view";
        /// <summary>Change and run campaigns</summary>
        public const string Manage = "notification-service:campaigns:manage";
    }

    public static class Dispatch
    {
        /// <summary>Read the delivery journal</summary>
        public const string View = "notification-service:dispatches:view";
        /// <summary>Retry given up deliveries</summary>
        public const string Retry = "notification-service:dispatches:retry";
        /// <summary>Pause, resume, cancel, send at once and hold deliveries</summary>
        public const string Manage = "notification-service:dispatches:manage";
    }

    public static class UserNotification
    {
        /// <summary>Read notifications of any user</summary>
        public const string View = "notification-service:user-notifications:view";
        /// <summary>Create notifications for users</summary>
        public const string Manage = "notification-service:user-notifications:manage";
    }
}

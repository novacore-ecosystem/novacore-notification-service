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
        /// <summary>Create</summary>
        public const string Create = "notification-service:templates:create";
        /// <summary>Change</summary>
        public const string Update = "notification-service:templates:update";
        /// <summary>Delete</summary>
        public const string Delete = "notification-service:templates:delete";
        /// <summary>Send a test message</summary>
        public const string SendTest = "notification-service:templates:send-test";
    }

    public static class Channel
    {
        /// <summary>Read channel settings</summary>
        public const string View = "notification-service:channels:view";
        /// <summary>Change</summary>
        public const string Update = "notification-service:channels:update";
    }

    public static class MailSettings
    {
        /// <summary>Read the mail delivery of the platform</summary>
        public const string View = "notification-service:mail-settings:view";
        /// <summary>Change</summary>
        public const string Update = "notification-service:mail-settings:update";
    }

    public static class Group
    {
        /// <summary>Read groups</summary>
        public const string View = "notification-service:groups:view";
        /// <summary>Create</summary>
        public const string Create = "notification-service:groups:create";
        /// <summary>Change</summary>
        public const string Update = "notification-service:groups:update";
    }

    public static class Rule
    {
        /// <summary>Read rules</summary>
        public const string View = "notification-service:rules:view";
        /// <summary>Create</summary>
        public const string Create = "notification-service:rules:create";
        /// <summary>Change</summary>
        public const string Update = "notification-service:rules:update";
        /// <summary>Delete</summary>
        public const string Delete = "notification-service:rules:delete";
    }

    public static class Campaign
    {
        /// <summary>Read campaigns</summary>
        public const string View = "notification-service:campaigns:view";
        /// <summary>Create</summary>
        public const string Create = "notification-service:campaigns:create";
        /// <summary>Change</summary>
        public const string Update = "notification-service:campaigns:update";
    }

    public static class Dispatch
    {
        /// <summary>Read the delivery journal</summary>
        public const string View = "notification-service:dispatches:view";
        /// <summary>Retry given up deliveries</summary>
        public const string Retry = "notification-service:dispatches:retry";
        /// <summary>Cancel</summary>
        public const string Cancel = "notification-service:dispatches:cancel";
        /// <summary>Pause, resume and hold</summary>
        public const string Pause = "notification-service:dispatches:pause";
        /// <summary>Send now</summary>
        public const string Send = "notification-service:dispatches:send";
    }

    public static class UserNotification
    {
        /// <summary>Read notifications of any user</summary>
        public const string View = "notification-service:user-notifications:view";
        /// <summary>Create</summary>
        public const string Create = "notification-service:user-notifications:create";
    }
}

namespace NovaCore.Notifications.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

public sealed record PermissionHistoryFile(
    string Name,
    PermissionEntry[] Added,
    string[] Removed);

namespace NovaCore.Notifications.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;

public sealed record PermissionCatalog(
    IReadOnlyDictionary<string, PermissionEntry> Present,
    IReadOnlySet<string> Removed);

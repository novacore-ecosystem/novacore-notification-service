using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Notifications.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools.
/// </summary>
public sealed class NotificationDbContextFactory : IDesignTimeDbContextFactory<NotificationDbContext>
{
    /// <summary>
    /// Creates a context without the application host.
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public NotificationDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=notification";

        var options = new DbContextOptionsBuilder<NotificationDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new NotificationDbContext(options);
    }
}

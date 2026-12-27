using NovaCore.BuildingBlock.Persistence.Ef.DbContext;
using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Persistence.Engine;

public sealed class NotificationDbContext(
    DbContextOptions<NotificationDbContext> options)
    : DbContextBase(options)
{
    public DbSet<NotificationTemplate> Templates { get; set; } = null!;
    public DbSet<NotificationChannel> Channels { get; set; } = null!;
    public DbSet<NotificationGroup> Groups { get; set; } = null!;
    public DbSet<NotificationRule> Rules { get; set; } = null!;
    public DbSet<NotificationCampaign> Campaigns { get; set; } = null!;
    public DbSet<UserNotification> UserNotifications { get; set; } = null!;
    public DbSet<Recipient> Recipients { get; set; } = null!;
    public DbSet<PlatformMailSettings> MailSettings { get; set; } = null!;
}

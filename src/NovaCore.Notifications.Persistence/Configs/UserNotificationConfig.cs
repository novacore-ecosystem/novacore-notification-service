namespace NovaCore.Notifications.Persistence.Configs;

public sealed class UserNotificationConfig : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        builder.ToTable("user_notifications");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Category)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Type)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder
            .Property(x => x.Body)
            .IsRequired();

        builder
            .Property(x => x.Priority)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.Id });
        builder.HasIndex(x => new { x.UserId, x.Status });

        builder.ConfigureCommonFields();
    }
}

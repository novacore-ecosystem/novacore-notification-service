namespace NovaCore.Notifications.Persistence.Configs;

public sealed class NotificationChannelConfig : IEntityTypeConfiguration<NotificationChannel>
{
    public void Configure(EntityTypeBuilder<NotificationChannel> builder)
    {
        builder.ToTable("notification_channels");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.ChannelType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder
            .Property(x => x.Settings)
            .HasJsonbConversion()
            .IsRequired();

        builder
            .HasIndex(x => new { x.ChannelType, x.AppId })
            .IsUnique()
            .AreNullsDistinct(false);

        builder.ConfigureCommonFields();
    }
}

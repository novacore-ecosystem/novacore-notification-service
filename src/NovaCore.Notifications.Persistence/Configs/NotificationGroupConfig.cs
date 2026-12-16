using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Persistence.Configs;

public sealed class NotificationGroupConfig : IEntityTypeConfiguration<NotificationGroup>
{
    public void Configure(EntityTypeBuilder<NotificationGroup> builder)
    {
        builder.ToTable("notification_groups");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder
            .Property(x => x.AudienceType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.ConfigureCommonFields();
    }
}

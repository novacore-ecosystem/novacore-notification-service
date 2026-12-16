namespace NovaCore.Notifications.Persistence.Configs;

public sealed class NotificationTemplateConfig : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("notification_templates");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasMaxLength(NotificationTemplate.MaxCodeLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(NotificationTemplate.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Channel)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder
            .Property(x => x.IsSystem)
            .IsRequired();

        builder.ComplexCollection(
            x => x.Translations,
            translations => translations.ToJson());

        builder
            .HasIndex(x => new { x.Code, x.Channel, x.AppId })
            .IsUnique()
            .AreNullsDistinct(false);

        builder.ConfigureCommonFields();
    }
}

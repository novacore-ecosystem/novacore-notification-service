namespace NovaCore.Notifications.Persistence.Configs;

public sealed class NotificationRuleConfig : IEntityTypeConfiguration<NotificationRule>
{
    public void Configure(EntityTypeBuilder<NotificationRule> builder)
    {
        builder.ToTable("notification_rules");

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
            .Property(x => x.EventType)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder.ComplexCollection(x => x.Targets, targets => targets.ToJson());

        builder.HasIndex(x => new { x.EventType, x.IsEnabled });

        builder.ConfigureCommonFields();
    }
}

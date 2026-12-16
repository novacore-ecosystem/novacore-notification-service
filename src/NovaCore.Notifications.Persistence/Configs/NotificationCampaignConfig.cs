namespace NovaCore.Notifications.Persistence.Configs;

public sealed class NotificationCampaignConfig : IEntityTypeConfiguration<NotificationCampaign>
{
    public void Configure(EntityTypeBuilder<NotificationCampaign> builder)
    {
        builder.ToTable("notification_campaigns");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(NotificationCampaign.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.ComplexProperty(x => x.Schedule, schedule => schedule.ToJson());

        builder.ComplexCollection(x => x.Targets, targets => targets.ToJson());

        builder
            .HasOne<NotificationGroup>()
            .WithMany()
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.Status, x.NextExecutionAt });
        builder.HasIndex(x => x.GroupId);

        builder.ConfigureCommonFields();
    }
}

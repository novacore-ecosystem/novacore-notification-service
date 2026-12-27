using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Persistence.Configs;

public sealed class PlatformMailSettingsConfig : IEntityTypeConfiguration<PlatformMailSettings>
{
    public void Configure(EntityTypeBuilder<PlatformMailSettings> builder)
    {
        builder.ToTable("platform_mail_settings");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder
            .Property(x => x.SenderEmail)
            .HasMaxLength(PlatformMailSettings.MaxSenderEmailLength)
            .IsRequired();

        builder
            .Property(x => x.SenderName)
            .HasMaxLength(PlatformMailSettings.MaxSenderNameLength)
            .IsRequired();

        builder
            .Property(x => x.EncryptedApiKey)
            .HasMaxLength(1000)
            .IsRequired();

        builder.ConfigureCommonFields();
    }
}

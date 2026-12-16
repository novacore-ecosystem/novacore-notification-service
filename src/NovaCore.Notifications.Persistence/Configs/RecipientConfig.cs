namespace NovaCore.Notifications.Persistence.Configs;

public sealed class RecipientConfig : IEntityTypeConfiguration<Recipient>
{
    public void Configure(EntityTypeBuilder<Recipient> builder)
    {
        builder.ToTable("recipients");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Email)
            .HasMaxLength(320)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(200);

        builder
            .Property(x => x.Language)
            .HasMaxLength(20);

        builder.HasIndex(x => x.Email);
        builder
            .HasIndex(x => x.Roles)
            .HasMethod("gin");

        builder.ConfigureCommonFields();
    }
}

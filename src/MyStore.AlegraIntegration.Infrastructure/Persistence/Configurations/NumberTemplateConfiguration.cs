using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class NumberTemplateConfiguration : IEntityTypeConfiguration<NumberTemplate>
{
    public void Configure(EntityTypeBuilder<NumberTemplate> builder)
    {
        builder.ToTable("NumberTemplates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlegraId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.AlegraId)
            .IsUnique();

        builder.Property(x => x.Prefix)
            .HasMaxLength(50);

        builder.Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Text)
            .HasMaxLength(200);

        builder.Property(x => x.DocumentType)
            .HasMaxLength(50);

        builder.Property(x => x.FullNumber)
            .HasMaxLength(100);

        builder.Property(x => x.FormattedNumber)
            .HasMaxLength(100);
    }
}
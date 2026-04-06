using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class PrintingTemplateConfiguration : IEntityTypeConfiguration<PrintingTemplate>
{
    public void Configure(EntityTypeBuilder<PrintingTemplate> builder)
    {
        builder.ToTable("PrintingTemplates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlegraId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.AlegraId)
            .IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PageSize)
            .HasMaxLength(50);

        builder.Property(x => x.SupportedPdfEngine)
            .HasMaxLength(100);
    }
}
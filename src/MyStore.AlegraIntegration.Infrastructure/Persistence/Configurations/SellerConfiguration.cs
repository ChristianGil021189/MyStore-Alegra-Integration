using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class SellerConfiguration : IEntityTypeConfiguration<Seller>
{
    public void Configure(EntityTypeBuilder<Seller> builder)
    {
        builder.ToTable("Sellers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlegraId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.AlegraId)
            .IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Identification)
            .HasMaxLength(50);

        builder.Property(x => x.Observations)
            .HasMaxLength(500);
    }
}
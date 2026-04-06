using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class ProductPriceConfiguration : IEntityTypeConfiguration<ProductPrice>
{
    public void Configure(EntityTypeBuilder<ProductPrice> builder)
    {
        builder.ToTable("ProductPrices");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.PriceType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.IsMain)
            .IsRequired();

        builder.Property(x => x.IsEdited)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductPrices)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PriceList)
            .WithMany(x => x.ProductPrices)
            .HasForeignKey(x => x.PriceListId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ProductId, x.PriceListId })
            .IsUnique();
    }
}
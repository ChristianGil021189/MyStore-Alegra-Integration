using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class ProductWarehouseStockConfiguration : IEntityTypeConfiguration<ProductWarehouseStock>
{
    public void Configure(EntityTypeBuilder<ProductWarehouseStock> builder)
    {
        builder.ToTable("ProductWarehouseStocks");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InitialQuantity)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.AvailableQuantity)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.MinQuantity)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.MaxQuantity)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductWarehouseStocks)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Warehouse)
            .WithMany(x => x.ProductWarehouseStocks)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ProductId, x.WarehouseId })
            .IsUnique();
    }
}
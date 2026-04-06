using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class SalesInvoiceConfiguration : IEntityTypeConfiguration<SalesInvoice>
{
    public void Configure(EntityTypeBuilder<SalesInvoice> builder)
    {
        builder.ToTable("SalesInvoices");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlegraId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.AlegraId)
            .IsUnique();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Annotation)
            .HasMaxLength(500);

        builder.Property(x => x.TermsConditions)
            .HasMaxLength(2000);

        builder.Property(x => x.Term)
            .HasMaxLength(100);

        builder.Property(x => x.Type)
            .HasMaxLength(50);

        builder.Property(x => x.PaymentForm)
            .HasMaxLength(50);

        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);

        builder.Property(x => x.CostCenter)
            .HasMaxLength(100);

        builder.Property(x => x.Subtotal).HasPrecision(18, 2);
        builder.Property(x => x.Discount).HasPrecision(18, 2);
        builder.Property(x => x.Tax).HasPrecision(18, 2);
        builder.Property(x => x.Total).HasPrecision(18, 2);
        builder.Property(x => x.TotalPaid).HasPrecision(18, 2);
        builder.Property(x => x.Balance).HasPrecision(18, 2);

        builder.HasOne(x => x.Client)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NumberTemplate)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.NumberTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Warehouse)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Station)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.StationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Seller)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.SellerId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(x => x.PriceList)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.PriceListId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PrintingTemplate)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.PrintingTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.SalesInvoice)
            .HasForeignKey(x => x.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Payments)
            .WithOne(x => x.SalesInvoice)
            .HasForeignKey(x => x.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
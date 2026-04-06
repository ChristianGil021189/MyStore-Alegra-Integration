using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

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

        builder.Property(x => x.PhonePrimary)
            .HasMaxLength(50);

        builder.Property(x => x.PhoneSecondary)
            .HasMaxLength(50);

        builder.Property(x => x.Fax)
            .HasMaxLength(50);

        builder.Property(x => x.Mobile)
            .HasMaxLength(50);

        builder.Property(x => x.Email)
            .HasMaxLength(200);

        builder.Property(x => x.Regime)
            .HasMaxLength(100);

        builder.Property(x => x.IdentificationType)
            .HasMaxLength(50);

        builder.Property(x => x.BranchOffice)
            .HasMaxLength(100);

        builder.Property(x => x.KindOfPerson)
            .HasMaxLength(50);

        builder.HasOne(x => x.Address)
            .WithOne()
            .HasForeignKey<Client>(x => x.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.IdentificationInfo)
            .WithOne()
            .HasForeignKey<Client>(x => x.IdentificationInfoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
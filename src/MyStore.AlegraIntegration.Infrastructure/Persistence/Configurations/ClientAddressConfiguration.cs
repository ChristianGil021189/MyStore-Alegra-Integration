using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class ClientAddressConfiguration : IEntityTypeConfiguration<ClientAddress>
{
    public void Configure(EntityTypeBuilder<ClientAddress> builder)
    {
        builder.ToTable("ClientAddresses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Address)
            .HasMaxLength(300);

        builder.Property(x => x.Department)
            .HasMaxLength(100);

        builder.Property(x => x.City)
            .HasMaxLength(100);
    }
}
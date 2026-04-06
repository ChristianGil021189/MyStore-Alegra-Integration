using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Configurations;

public class ClientIdentificationConfiguration : IEntityTypeConfiguration<ClientIdentification>
{
    public void Configure(EntityTypeBuilder<ClientIdentification> builder)
    {
        builder.ToTable("ClientIdentifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasMaxLength(50);

        builder.Property(x => x.Number)
            .HasMaxLength(50);
    }
}
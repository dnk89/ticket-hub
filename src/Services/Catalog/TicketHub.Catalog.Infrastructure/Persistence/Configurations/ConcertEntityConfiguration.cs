using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Infrastructure.Persistence.Configurations;

public class ConcertEntityConfiguration : IEntityTypeConfiguration<Concert>
{
    public void Configure(EntityTypeBuilder<Concert> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.TicketPrice).HasPrecision(18, 2);
    }
}
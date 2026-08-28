using EcommercePlatform.StockService.Domain.Entities.Stocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePlatform.StockService.Infrastructure.Persistence.Configurations;

public sealed class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.ProductId)
            .IsRequired();

        builder.HasIndex(s => s.ProductId)
            .IsUnique();

        builder.Property(s => s.Quantity)
            .IsRequired();

        builder.Property(s => s.ReservedQuantity)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Ignore(s => s.AvailableQuantity);

        builder.HasData(
            new { Id = Guid.Parse("3fa85f64-5717-4562-b3fc-1c963f66afaa"), ProductId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"), Quantity = 100, ReservedQuantity = 0 },
            new { Id = Guid.Parse("3fa84f64-5717-4562-b3fc-1c963f66afaa"), ProductId = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"), Quantity = 100, ReservedQuantity = 0 }
        );
    }
}

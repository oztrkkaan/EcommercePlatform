using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePlatform.StockService.Infrastructure.Persistence.Configurations;

public sealed class StockTransactionConfiguration : IEntityTypeConfiguration<StockTransaction>
{
    public void Configure(EntityTypeBuilder<StockTransaction> builder)
    {
        builder.ToTable("StockTransactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.OrderItemId)
            .IsRequired();

        builder.Property(t => t.StockId)
            .IsRequired();

        builder.HasOne(t => t.Stock)
            .WithMany(s => s.Transactions)
            .HasForeignKey(t => t.StockId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.IdempotencyKey)
            .IsRequired();

        builder.HasIndex(t => new { t.IdempotencyKey, t.ProductId })
            .IsUnique();

        builder.Property(t => t.ProductId)
            .IsRequired();

        builder.Property(t => t.Quantity)
            .IsRequired();

        builder.Property(t => t.MovementType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.CreatedAt)
            .IsRequired();
    }
}

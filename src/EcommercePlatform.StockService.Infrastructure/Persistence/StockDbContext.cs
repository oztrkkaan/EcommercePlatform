using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using EcommercePlatform.StockService.Domain.Entities.Stocks;
using EcommercePlatform.StockService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.StockService.Infrastructure.Persistence;

public sealed class StockDbContext : DbContext
{
    public StockDbContext(DbContextOptions<StockDbContext> options) : base(options)
    {
    }

    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new StockConfiguration());
        modelBuilder.ApplyConfiguration(new StockTransactionConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}

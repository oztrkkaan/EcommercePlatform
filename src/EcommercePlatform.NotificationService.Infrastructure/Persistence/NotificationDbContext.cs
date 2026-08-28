using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories;
using EcommercePlatform.NotificationService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.NotificationService.Infrastructure.Persistence;

public sealed class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    public DbSet<NotificationHistory> NotificationHistories => Set<NotificationHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new NotificationHistoryConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}

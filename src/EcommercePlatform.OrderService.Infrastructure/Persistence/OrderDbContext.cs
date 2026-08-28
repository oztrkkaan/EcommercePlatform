using EcommercePlatform.OrderService.Domain.Entities.Customers;
using EcommercePlatform.OrderService.Domain.Entities.OrderItems;
using EcommercePlatform.OrderService.Domain.Entities.Orders;
using EcommercePlatform.OrderService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.OrderService.Infrastructure.Persistence;

public sealed class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderCustomer> OrderCustomers => Set<OrderCustomer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
        modelBuilder.ApplyConfiguration(new OrderCustomerConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}

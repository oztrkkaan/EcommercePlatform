using EcommercePlatform.OrderService.Domain.Entities.Orders;
using EcommercePlatform.OrderService.Domain.Interfaces.Repositories;
using EcommercePlatform.OrderService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.OrderService.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<bool> ExistsByIdempotentKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
        => await _context.Orders
            .AnyAsync(o => o.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
        => await _context.Orders.AddAsync(order, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}

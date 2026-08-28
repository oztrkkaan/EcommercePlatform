using EcommercePlatform.OrderService.Domain.Entities.Customers;
using EcommercePlatform.OrderService.Domain.Interfaces.Repositories;
using EcommercePlatform.OrderService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.OrderService.Infrastructure.Repositories;

public sealed class OrderCustomerRepository : IOrderCustomerRepository
{
    private readonly OrderDbContext _context;

    public OrderCustomerRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<OrderCustomer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.OrderCustomers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
}

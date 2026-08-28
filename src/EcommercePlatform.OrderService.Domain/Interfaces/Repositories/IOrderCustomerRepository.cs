using EcommercePlatform.OrderService.Domain.Entities.Customers;

namespace EcommercePlatform.OrderService.Domain.Interfaces.Repositories;

public interface IOrderCustomerRepository
{
    Task<OrderCustomer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

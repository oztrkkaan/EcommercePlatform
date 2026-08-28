using EcommercePlatform.StockService.Domain.Entities.Stocks;

namespace EcommercePlatform.StockService.Domain.Interfaces.Repositories;

public interface IStockRepository
{
    Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task AddAsync(Stock stock, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

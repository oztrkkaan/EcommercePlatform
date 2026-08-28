using EcommercePlatform.StockService.Domain.Entities.StockTransactions;

namespace EcommercePlatform.StockService.Domain.Interfaces.Repositories;

public interface IStockTransactionRepository
{
    Task<bool> ExistsByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default);
    Task AddAsync(StockTransaction transaction, CancellationToken cancellationToken = default);
}

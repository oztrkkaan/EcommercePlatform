using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using EcommercePlatform.StockService.Domain.Interfaces.Repositories;
using EcommercePlatform.StockService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.StockService.Infrastructure.Repositories;

public sealed class StockTransactionRepository : IStockTransactionRepository
{
    private readonly StockDbContext _context;

    public StockTransactionRepository(StockDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
        => await _context.StockTransactions
            .AnyAsync(t => t.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddAsync(StockTransaction transaction, CancellationToken cancellationToken = default)
        => await _context.StockTransactions.AddAsync(transaction, cancellationToken);
}

using EcommercePlatform.StockService.Application.Exceptions;
using EcommercePlatform.StockService.Domain.Entities.Stocks;
using EcommercePlatform.StockService.Domain.Interfaces.Repositories;
using EcommercePlatform.StockService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EcommercePlatform.StockService.Infrastructure.Repositories;

public sealed class StockRepository : IStockRepository
{
    private readonly StockDbContext _context;

    public StockRepository(StockDbContext context)
    {
        _context = context;
    }

    public async Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        => await _context.Stocks
            .FirstOrDefaultAsync(s => s.ProductId == productId, cancellationToken);

    public async Task AddAsync(Stock stock, CancellationToken cancellationToken = default)
        => await _context.Stocks.AddAsync(stock, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        when (ex.InnerException is NpgsqlException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new UniqueViolationException("A unique constraint violation occurred.", ex);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new DbConcurrencyException("A concurrency violation occurred.", ex);
        }
        catch (Exception)
        {
            throw;
        }
    }
}

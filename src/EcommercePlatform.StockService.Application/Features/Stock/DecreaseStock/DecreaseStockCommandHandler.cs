using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using EcommercePlatform.StockService.Domain.Entities.Stocks.Exceptions;
using EcommercePlatform.StockService.Domain.Interfaces.Repositories;
using MediatR;

namespace EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;

public sealed class DecreaseStockCommandHandler : IRequestHandler<DecreaseStockCommand, DecreaseStockResult>
{
    private readonly IStockRepository _stockRepository;
    private readonly IStockTransactionRepository _stockTransactionRepository;

    public DecreaseStockCommandHandler(
        IStockRepository stockRepository,
        IStockTransactionRepository stockTransactionRepository)
    {
        _stockRepository = stockRepository;
        _stockTransactionRepository = stockTransactionRepository;
    }

    public async Task<DecreaseStockResult> Handle(DecreaseStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByProductIdAsync(request.ProductId, cancellationToken);

        if (stock is null) return new DecreaseStockResult(DecreaseStockStatus.InsufficientStock, "Stock record not found.");

        try
        {
            stock.IncreaseReservedQuantity(request.Quantity);

            //IdempotenctKey ve ProductId birlikte olacak şekilde Unique constraint index eklendi.
            //Tekrar kontrol edilmesine gerek kalmıyor.

            var transaction = new StockTransaction(
                request.OrderItemId,
                request.IdempotencyKey,
                request.ProductId,
                request.Quantity,
                StockMovementType.Decrease);

            await _stockTransactionRepository.AddAsync(transaction, cancellationToken);
            await _stockRepository.SaveChangesAsync(cancellationToken);

            return new DecreaseStockResult(DecreaseStockStatus.Success);
        }
        catch (InsufficientStockException ex)
        {
            return new DecreaseStockResult(DecreaseStockStatus.InsufficientStock, ex.Message);
        }
        catch (Exception ex)
        {
            return new DecreaseStockResult(DecreaseStockStatus.Error, $"An unexpected error occurred. Message: {ex.Message}");
        }
    }
}


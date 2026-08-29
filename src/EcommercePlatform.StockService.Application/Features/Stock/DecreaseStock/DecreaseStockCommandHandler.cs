using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using EcommercePlatform.StockService.Domain.Entities.Stocks.Exceptions;
using EcommercePlatform.StockService.Domain.Interfaces.Repositories;
using MediatR;
using EcommercePlatform.StockService.Application.Exceptions;
using Polly;
using Polly.Retry;

namespace EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;

public sealed class DecreaseStockCommandHandler : IRequestHandler<DecreaseStockCommand, DecreaseStockResult>
{
    private readonly IStockRepository _stockRepository;
    private readonly IStockTransactionRepository _stockTransactionRepository;

    private static readonly ResiliencePipeline _concurrencyRetryPipeline =
        new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<DbConcurrencyException>(),
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                Delay = TimeSpan.FromMilliseconds(200)
            })
            .Build();

    public DecreaseStockCommandHandler(
        IStockRepository stockRepository,
        IStockTransactionRepository stockTransactionRepository)
    {
        _stockRepository = stockRepository;
        _stockTransactionRepository = stockTransactionRepository;
    }

    public async Task<DecreaseStockResult> Handle(DecreaseStockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await _concurrencyRetryPipeline.ExecuteAsync(
                async ct => await DecreaseStockAsync(request, ct),
                cancellationToken);
        }
        catch (DbConcurrencyException)
        {
            return new DecreaseStockResult(
                DecreaseStockStatus.Error,
                "The operation could not be completed due to repeated concurrency conflicts. Please try again.");
        }
        catch (Exception ex)
        {
            return new DecreaseStockResult(DecreaseStockStatus.Error, $"An unexpected error occurred. Message: {ex.Message}");
        }
    }

    private async Task<DecreaseStockResult> DecreaseStockAsync(DecreaseStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByProductIdAsync(request.ProductId, cancellationToken);

        if (stock is null)
            return new DecreaseStockResult(DecreaseStockStatus.InsufficientStock, "Stock record not found.");

        try
        {
            stock.DecreaseQuantity(request.Quantity);

            //IdempotenctKey ve ProductId birlikte olacak şekilde Unique constraint index eklendi.
            //Tekrar kontrol edilmesine gerek kalmıyor.

            var transaction = new StockTransaction(
                stock.Id,
                request.OrderItemId,
                request.IdempotencyKey,
                request.ProductId,
                request.Quantity,
                StockMovementType.Decrease);

            stock.AddTransaction(transaction);

            await _stockRepository.SaveChangesAsync(cancellationToken);

            return new DecreaseStockResult(DecreaseStockStatus.Success);
        }
        catch (InsufficientStockException ex)
        {
            return new DecreaseStockResult(DecreaseStockStatus.InsufficientStock, ex.Message);
        }
        catch (UniqueViolationException)
        {
            return new DecreaseStockResult(DecreaseStockStatus.Success);
        }
    }
}


using MediatR;

namespace EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;

public sealed record DecreaseStockCommand(
    Guid OrderItemId,
    Guid IdempotencyKey,
    Guid ProductId,
    int Quantity) : IRequest<DecreaseStockResult>;

public sealed record DecreaseStockResult(
    DecreaseStockStatus Status,
    string? FailureReason = null
    );



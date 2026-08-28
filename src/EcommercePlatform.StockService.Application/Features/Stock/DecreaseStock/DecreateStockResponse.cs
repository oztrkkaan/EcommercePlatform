namespace EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;

public sealed record DecreateStockResponse(DecreaseStockStatus Status, string? FailureReason = null);

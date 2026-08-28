namespace EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients.StockService.Models;

internal sealed record DecreaseStockHtttpRequest(Guid OrderItemId, Guid IdempotencyKey, Guid ProductId, int Quantity);

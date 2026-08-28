namespace EcommercePlatform.Contracts.Events;

public record StockDecreaseItemResultEvent(
    Guid OrderId,
    Guid OrderItemId,
    Guid ProductId,
    string ResultStatus,
    string? FailureReason);

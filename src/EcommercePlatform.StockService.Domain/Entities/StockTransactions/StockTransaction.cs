namespace EcommercePlatform.StockService.Domain.Entities.StockTransactions;

public class StockTransaction
{
    public StockTransaction(
        Guid orderItemId,
        Guid idempotencyKey,
        Guid productId,
        int quantity,
        StockMovementType movementType)
    {
        Id = Guid.CreateVersion7();
        OrderItemId = orderItemId;
        IdempotencyKey = idempotencyKey;
        ProductId = productId;
        Quantity = quantity;
        MovementType = movementType;
        CreatedAt = DateTime.UtcNow;
    }

    private StockTransaction() { }

    public Guid Id { get; private set; }

    public Guid OrderItemId { get; private set; }

    public Guid IdempotencyKey { get; private set; }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public StockMovementType MovementType { get; private set; }

    public DateTime CreatedAt { get; private set; }
}

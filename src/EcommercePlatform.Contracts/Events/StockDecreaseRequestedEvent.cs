namespace EcommercePlatform.Contracts.Events;

public record StockDecreaseRequestedEvent
{
    public Guid OrderId { get; init; }
    public List<OrderItemMessage> Items { get; init; } = new();
    public CustomerDto CustomerDto { get; init; } = new();

    protected StockDecreaseRequestedEvent() { }

    public StockDecreaseRequestedEvent(Guid orderId, List<OrderItemMessage> items, CustomerDto customerDto)
    {
        OrderId = orderId;
        Items = items;
        CustomerDto = customerDto;
    }
}

public record OrderItemMessage
{
    public Guid OrderItemId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public Guid IdempotencyKey { get; init; }

    protected OrderItemMessage() { }

    public OrderItemMessage(Guid orderItemId, Guid productId, int quantity, Guid idempotencyKey)
    {
        OrderItemId = orderItemId;
        ProductId = productId;
        Quantity = quantity;
        IdempotencyKey = idempotencyKey;
    }
}

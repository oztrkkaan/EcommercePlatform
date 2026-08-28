using EcommercePlatform.OrderService.Domain.Entities.OrderItems.Enums;
using EcommercePlatform.OrderService.Domain.Entities.Orders;

namespace EcommercePlatform.OrderService.Domain.Entities.OrderItems;

public class OrderItem
{
    public OrderItem(
      Guid productId,
      int quantity,
      decimal unitPrice)
    {
        Id = Guid.NewGuid();

        SetProductId(productId);
        SetQuantity(quantity);
        SetUnitPrice(unitPrice);

        Status = OrderItemStatus.Pending;
    }

    private OrderItem() { }

    public Guid Id { get; private set; }

    public Guid OrderId { get; private set; }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    public OrderItemStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public virtual Order Order { get; private set; } = null!;

    public void MarkAsSuccess()
    {
        Status = OrderItemStatus.Success;
    }

    public void MarkAsInsufficientStock(string? reason = null)
    {
        Status = OrderItemStatus.InsufficientStock;
        FailureReason = reason;
    }

    public void MarkAsError(string? reason = null)
    {
        Status = OrderItemStatus.Error;
        FailureReason = reason;
    }

    private void SetProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new InvalidOperationException("Product ID cannot be null or empty.");
        }
        ProductId = productId;
    }
    private void SetQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        Quantity = quantity;
    }
    private void SetUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
        {
            throw new InvalidOperationException("Unit price must be greater than zero.");
        }

        UnitPrice = unitPrice;
    }
}


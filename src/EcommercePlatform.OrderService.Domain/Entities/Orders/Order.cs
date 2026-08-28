using EcommercePlatform.OrderService.Domain.Entities.Customers;
using EcommercePlatform.OrderService.Domain.Entities.OrderItems;
using EcommercePlatform.OrderService.Domain.Entities.Orders.Enums;
using EcommercePlatform.OrderService.Domain.Shared;

namespace EcommercePlatform.OrderService.Domain.Entities.Orders;

public class Order : IAuditable
{
    public Order(Guid CustomerId, List<OrderItem> orderItems, Guid idempotentKey)
    {
        SetCustomerId(CustomerId);
        SetIdempotentKey(idempotentKey);
        SetOrderItems(orderItems);
        SetTotalAmount(orderItems);
        
        Id = Guid.CreateVersion7();
        CreatedAt = DateTime.UtcNow;
        Status = OrderStatus.Pending;
    }

    public Order() { }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderCustomer? Customer { get; private set; }
    public decimal TotalAmount { get; private set; }
    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public Guid IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public OrderStatus Status { get; private set; }

    public void MarkAsCompleted()
    {
        Status = OrderStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCancelled()
    {
        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    private void SetOrderItems(List<OrderItem> orderItems)
    {
        if (orderItems == null || !orderItems.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item.");
        }

        _items.Clear();

        foreach (var item in orderItems)
        {
            _items.Add(item);
        }
    }

    private void SetIdempotentKey(Guid idempotencyKey)
    {
        if (idempotencyKey == Guid.Empty)
        {
            throw new InvalidOperationException("idempotency key cannot be null or empty.");
        }

        IdempotencyKey = idempotencyKey;
    }

    private void SetCustomerId(Guid customerId)
    {
        if (customerId == Guid.Empty)
        {
            throw new InvalidOperationException("Customer ID cannot be null or empty.");
        }

        CustomerId = customerId;
    }

    private void SetTotalAmount(List<OrderItem> orderItems)
    {
        if (orderItems == null || !orderItems.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item.");
        }

        TotalAmount = orderItems.Sum(item => item.TotalPrice);
    }
}

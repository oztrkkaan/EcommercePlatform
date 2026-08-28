using EcommercePlatform.StockService.Domain.Entities.Stocks.Exceptions;

namespace EcommercePlatform.StockService.Domain.Entities.Stocks;

public class Stock
{
    public Stock(Guid productId, int quantity)
    {
        SetProductId(productId);
        SetQuantity(quantity);

        Id = Guid.CreateVersion7();
        ReservedQuantity = 0;
    }

    private Stock() { }

    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public int ReservedQuantity { get; private set; }

    public int AvailableQuantity => Quantity - ReservedQuantity;

    private void SetProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));
        }

        ProductId = productId;
    }

    private void SetQuantity(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity cannot be negative.");
        }

        Quantity = quantity;
    }

    public void IncreaseQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Quantity += quantity;
    }

    public void IncreaseReservedQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (!HasAvailableQuantity(quantity))
        {
            throw new InsufficientStockException();
        }

        ReservedQuantity += quantity;
    }

    public bool HasAvailableQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        return AvailableQuantity > quantity;
    }
}

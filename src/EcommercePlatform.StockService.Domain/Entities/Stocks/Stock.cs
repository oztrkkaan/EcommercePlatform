using EcommercePlatform.StockService.Domain.Entities.StockTransactions;
using EcommercePlatform.StockService.Domain.Entities.Stocks.Exceptions;

namespace EcommercePlatform.StockService.Domain.Entities.Stocks;

public class Stock
{
    private readonly List<StockTransaction> _transactions = new();

    public Stock(Guid productId, int quantity)
    {
        SetProductId(productId);
        SetQuantity(quantity);

        Id = Guid.CreateVersion7();
    }

    private Stock() { }

    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public IReadOnlyCollection<StockTransaction> Transactions => _transactions.AsReadOnly();

    public void AddTransaction(StockTransaction transaction)
    {
        if (transaction.StockId != Id)
        {
            throw new ArgumentException(
                "The transaction's stock ID does not match the stock's ID.",
                nameof(transaction));
        }
        _transactions.Add(transaction);
    }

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

    public void DecreaseQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (!HasAvailableQuantity(quantity))
        {
            throw new InsufficientStockException();
        }

        Quantity -= quantity;
    }

    public bool HasAvailableQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        return Quantity >= quantity;
    }
}

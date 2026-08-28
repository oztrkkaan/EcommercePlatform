namespace EcommercePlatform.StockService.Domain.Entities.Stocks.Exceptions;
public class InsufficientStockException : Exception
{
    private const string InsufficientStockMessage = "Insufficient stock available for the requested quantity.";
    public InsufficientStockException() : base(InsufficientStockMessage) { }
}

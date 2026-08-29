namespace EcommercePlatform.StockService.Application.Exceptions;

public class DbConcurrencyException : Exception
{
    public DbConcurrencyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

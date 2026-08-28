namespace EcommercePlatform.OrderService.Domain.Shared;

public interface IAuditable
{
    DateTime CreatedAt { get; }
    DateTime? UpdatedAt { get; }
}

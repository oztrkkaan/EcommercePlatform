namespace EcommercePlatform.Contracts.Events;

public record OrderStatusUpdatedEvent(
    Guid OrderId,
    string Status,
    List<OrderItemDetailDto> OrderItemDetail,
    CustomerDto CustomerDto);

public record OrderItemDetailDto(Guid ProductId, string ResultStatus, string FailureReason);

public record CustomerDto ()
{
    public string Email { get; init; } = "example@customer.com";
    public string PhoneNumber { get; init; } = "+905550000000";
};

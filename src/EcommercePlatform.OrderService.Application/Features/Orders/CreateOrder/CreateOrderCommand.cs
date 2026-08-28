using MediatR;

namespace EcommercePlatform.OrderService.Application.Features.Orders.CreateOrder;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    Guid IdempotentKey,
    List<CreateOrderItemDto> Items) : IRequest<CreateOrderCommandResponse>;

public sealed record CreateOrderItemDto(
    Guid ProductId,
    int Quantity,
    decimal UnitPrice);

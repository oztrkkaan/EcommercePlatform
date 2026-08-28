using MediatR;

namespace EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderStatus;

public sealed record UpdateOrderStatusCommand(
    Guid OrderId,
    string Status) : IRequest;

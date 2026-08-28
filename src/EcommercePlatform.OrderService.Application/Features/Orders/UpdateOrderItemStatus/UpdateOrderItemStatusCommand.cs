using MediatR;

namespace EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderItemStatus;

public sealed record UpdateOrderItemStatusCommand(
    Guid OrderId,
    Guid OrderItemId,
    string ResultStatus,
    string? FailureReason) : IRequest;

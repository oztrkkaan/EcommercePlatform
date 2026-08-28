using EcommercePlatform.OrderService.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderItemStatus;

public sealed class UpdateOrderItemStatusCommandHandler : IRequestHandler<UpdateOrderItemStatusCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<UpdateOrderItemStatusCommandHandler> _logger;

    public UpdateOrderItemStatusCommandHandler(
        IOrderRepository orderRepository,
        ILogger<UpdateOrderItemStatusCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Handle(UpdateOrderItemStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
        {
            _logger.LogWarning("Order not found for OrderId: {OrderId}", request.OrderId);
            return;
        }

        var item = order.Items.FirstOrDefault(i => i.Id == request.OrderItemId);

        if (item is null)
        {
            _logger.LogWarning(
                "OrderItem not found. OrderId: {OrderId}, OrderItemId: {OrderItemId}",
                request.OrderId, request.OrderItemId);
            return;
        }

        switch (request.ResultStatus)
        {
            case "Success":
                item.MarkAsSuccess();
                break;
            case "InsufficientStock":
                item.MarkAsInsufficientStock(request.FailureReason);
                break;
            default:
                item.MarkAsError(request.FailureReason);
                break;
        }

        await _orderRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "OrderItem {OrderItemId} status updated to {Status}",
            request.OrderItemId, request.ResultStatus);
    }
}

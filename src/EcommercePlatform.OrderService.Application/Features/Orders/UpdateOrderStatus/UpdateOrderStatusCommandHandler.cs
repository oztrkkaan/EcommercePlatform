using EcommercePlatform.OrderService.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderStatus;

public sealed class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<UpdateOrderStatusCommandHandler> _logger;

    public UpdateOrderStatusCommandHandler(
        IOrderRepository orderRepository,
        ILogger<UpdateOrderStatusCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
        {
            _logger.LogWarning("Order not found for OrderId: {OrderId}", request.OrderId);
            return;
        }

        if (request.Status == "Completed")
            order.MarkAsCompleted();
        else
            order.MarkAsCancelled();

        await _orderRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Order {OrderId} status updated to {Status}", request.OrderId, request.Status);
    }
}

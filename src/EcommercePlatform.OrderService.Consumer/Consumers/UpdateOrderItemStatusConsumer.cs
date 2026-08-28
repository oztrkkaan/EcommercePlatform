using EcommercePlatform.Contracts.Events;
using EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderItemStatus;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.OrderService.Consumer.Consumers;

public sealed class UpdateOrderItemStatusConsumer : IConsumer<StockDecreaseItemResultEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<UpdateOrderItemStatusConsumer> _logger;

    public UpdateOrderItemStatusConsumer(
        IMediator mediator,
        ILogger<UpdateOrderItemStatusConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<StockDecreaseItemResultEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation(
            "Consuming StockDecreaseItemResultEvent. OrderId: {OrderId}, OrderItemId: {OrderItemId}, Result: {Result}",
            message.OrderId, message.OrderItemId, message.ResultStatus);

        await _mediator.Send(
            new UpdateOrderItemStatusCommand(
                message.OrderId,
                message.OrderItemId,
                message.ResultStatus,
                message.FailureReason),
            context.CancellationToken);
    }
}

using EcommercePlatform.Contracts.Events;
using EcommercePlatform.OrderService.Application.Features.Orders.UpdateOrderStatus;
using EcommercePlatform.OrderService.Application.Notifications;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.OrderService.Consumer.Consumers;

public sealed class OrderStatusUpdatedConsumer : IConsumer<OrderStatusUpdatedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderStatusUpdatedConsumer> _logger;

    public OrderStatusUpdatedConsumer(
        IMediator mediator,
        ILogger<OrderStatusUpdatedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderStatusUpdatedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation(
            "Consuming OrderStatusUpdatedEvent for OrderId: {OrderId}, Status: {Status}",
            message.OrderId, message.Status);

        await _mediator.Send(
            new UpdateOrderStatusCommand(message.OrderId, message.Status),
            context.CancellationToken);

        var now = DateTime.UtcNow;

        await context.Publish(new SendNotificationEvent
        {
            Type = NotificationType.Email,
            Content = OrderNotificationTemplates.GetEmailContent(message.OrderId, message.Status, message.OrderItemDetail),
            Receiver = message.CustomerDto.Email,
            CreatedAt = now
        }, context.CancellationToken);

        await context.Publish(new SendNotificationEvent
        {
            Type = NotificationType.SMS,
            Content = OrderNotificationTemplates.GetSmsContent(message.OrderId, message.Status, message.OrderItemDetail),
            Receiver = message.CustomerDto.PhoneNumber,
            CreatedAt = now
        }, context.CancellationToken);

        _logger.LogInformation(
            "Published Email and SMS notifications for OrderId: {OrderId}",
            message.OrderId);
    }
}

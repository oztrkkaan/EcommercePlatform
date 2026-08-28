using EcommercePlatform.Contracts.Events;
using EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients.StockService;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.StockService.Consumer.Consumers;

public sealed class StockDecreaseRequestedConsumer : IConsumer<StockDecreaseRequestedEvent>
{
    private readonly StockServiceHttpClient _stockServiceHttpClient;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<StockDecreaseRequestedConsumer> _logger;

    public StockDecreaseRequestedConsumer(
        StockServiceHttpClient stockServiceHttpClient,
        IPublishEndpoint publishEndpoint,
        ILogger<StockDecreaseRequestedConsumer> logger)
    {
        _stockServiceHttpClient = stockServiceHttpClient;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<StockDecreaseRequestedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Consuming StockDecreaseRequestedEvent for OrderId: {OrderId}", message.OrderId);

        List<OrderItemDetailDto> results = [];

        foreach (var item in message.Items)
        {
            try
            {
                var result = await _stockServiceHttpClient.DecreaseStockAsync(
                    item.OrderItemId,
                    item.IdempotencyKey,
                    item.ProductId,
                    item.Quantity,
                    context.CancellationToken);

                results.Add(new OrderItemDetailDto(item.ProductId, result.ResultStatus, result.FailureReason ?? string.Empty));

                await _publishEndpoint.Publish(
                    new StockDecreaseItemResultEvent(
                        message.OrderId,
                        item.OrderItemId,
                        item.ProductId,
                        result.ResultStatus,
                        result.FailureReason),
                    context.CancellationToken);

                if (result.ResultStatus != "Success")
                {
                    _logger.LogWarning(
                        "Stock decrease failed for ProductId: {ProductId}. Reason: {Reason}",
                        item.ProductId, result.FailureReason);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Technical error decreasing stock for ProductId: {ProductId}", item.ProductId);

                await _publishEndpoint.Publish(
                    new StockDecreaseItemResultEvent(
                        message.OrderId,
                        item.OrderItemId,
                        item.ProductId,
                        "Error",
                        ex.Message),
                    context.CancellationToken);
            }
        }

        _logger.LogInformation("Publishing OrderStatusUpdatedEvent. OrderId: {OrderId}, Status: {Status}", message.OrderId, "Completed");

        await _publishEndpoint.Publish(
            new OrderStatusUpdatedEvent(message.OrderId, "Completed", results, message.CustomerDto),
            context.CancellationToken);
    }
}

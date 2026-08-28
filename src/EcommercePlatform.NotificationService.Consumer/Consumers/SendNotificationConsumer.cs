using EcommercePlatform.Contracts.Events;
using EcommercePlatform.NotificationService.Infrastructure.HttpClients.NotificationService;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.NotificationService.Consumer.Consumers;

public sealed class SendNotificationConsumer : IConsumer<SendNotificationEvent>
{
    private readonly NotificationServiceHttpClient _notificationServiceHttpClient;
    private readonly ILogger<SendNotificationConsumer> _logger;

    public SendNotificationConsumer(
        NotificationServiceHttpClient notificationServiceHttpClient,
        ILogger<SendNotificationConsumer> logger)
    {
        _notificationServiceHttpClient = notificationServiceHttpClient;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SendNotificationEvent> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Consuming SendNotificationEvent. Type: {Type}, Receiver: {Receiver}",
            message.Type, message.Receiver);

        try
        {
            await _notificationServiceHttpClient.SendAsync(
                (int)message.Type,
                message.Content,
                message.Receiver,
                context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send notification. Receiver: {Receiver}",
                message.Receiver);

            throw;
        }

        _logger.LogInformation(
            "Successfully forwarded SendNotificationEvent to API. Receiver: {Receiver}",
            message.Receiver);
    }
}

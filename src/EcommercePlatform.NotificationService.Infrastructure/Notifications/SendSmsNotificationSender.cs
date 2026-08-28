using EcommercePlatform.NotificationService.Application.Abstractions;
using EcommercePlatform.NotificationService.Infrastructure.HttpClients;

namespace EcommercePlatform.NotificationService.Infrastructure.Notifications;

public sealed class SendSmsNotificationSender : ISendNotificationSender
{
    private readonly SendSmsHttpClient _sendSmsHttpClient;

    public SendSmsNotificationSender(SendSmsHttpClient sendSmsHttpClient)
    {
        _sendSmsHttpClient = sendSmsHttpClient;
    }

    public Task SendAsync(string receiver, string content, CancellationToken cancellationToken = default)
    {
        return _sendSmsHttpClient.SendAsync(receiver, content, cancellationToken);
    }
}

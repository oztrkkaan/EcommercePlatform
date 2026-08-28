using EcommercePlatform.NotificationService.Application.Abstractions;
using EcommercePlatform.NotificationService.Infrastructure.HttpClients;

namespace EcommercePlatform.NotificationService.Infrastructure.Notifications;

public sealed class SendEmailNotificationSender : ISendNotificationSender
{
    private readonly SendEmailHttpClient _sendEmailHttpClient;

    public SendEmailNotificationSender(SendEmailHttpClient sendEmailHttpClient)
    {
        _sendEmailHttpClient = sendEmailHttpClient;
    }

    public Task SendAsync(string receiver, string content, CancellationToken cancellationToken = default)
    {
        return _sendEmailHttpClient.SendAsync(receiver, content, cancellationToken);
    }
}

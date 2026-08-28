namespace EcommercePlatform.NotificationService.Application.Abstractions;

public interface ISendNotificationSender
{
    Task SendAsync(string receiver, string content, CancellationToken cancellationToken = default);
}

using EcommercePlatform.NotificationService.Application.Abstractions;
using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;

namespace EcommercePlatform.NotificationService.Infrastructure.Notifications;

public sealed class SendNotificationSenderFactory : ISendNotificationSenderFactory
{
    private readonly SendSmsNotificationSender _smsSender;
    private readonly SendEmailNotificationSender _emailSender;

    public SendNotificationSenderFactory(
        SendSmsNotificationSender smsSender,
        SendEmailNotificationSender emailSender)
    {
        _smsSender = smsSender;
        _emailSender = emailSender;
    }

    public ISendNotificationSender GetSender(NotificationType type)
    {
        return type switch
        {
            NotificationType.SMS => _smsSender,
            NotificationType.Email => _emailSender,
            _ => throw new NotSupportedException($"Notification type '{type}' is not supported.")
        };
    }
}

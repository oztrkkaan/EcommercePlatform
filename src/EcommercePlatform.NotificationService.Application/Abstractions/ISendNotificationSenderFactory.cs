using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;

namespace EcommercePlatform.NotificationService.Application.Abstractions;

public interface ISendNotificationSenderFactory
{
    ISendNotificationSender GetSender(NotificationType type);
}

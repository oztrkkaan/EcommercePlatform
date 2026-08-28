using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;
using MediatR;

namespace EcommercePlatform.NotificationService.Application.Features.SendNotification;

public record SendNotificationNotification(
    NotificationType Type,
    string Content,
    string Receiver) : INotification;

using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories;
using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;

namespace EcommercePlatform.NotificationService.Application.Abstractions.Repositories;

public interface INotificationHistoryRepository
{
    Task AddAsync(NotificationHistory notificationHistory, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

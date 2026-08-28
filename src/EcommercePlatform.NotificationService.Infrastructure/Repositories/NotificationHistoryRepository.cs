using EcommercePlatform.NotificationService.Application.Abstractions.Repositories;
using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories;
using EcommercePlatform.NotificationService.Infrastructure.Persistence;

namespace EcommercePlatform.NotificationService.Infrastructure.Repositories;

public sealed class NotificationHistoryRepository : INotificationHistoryRepository
{
    private readonly NotificationDbContext _dbContext;

    public NotificationHistoryRepository(NotificationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(NotificationHistory notificationHistory, CancellationToken cancellationToken = default)
    {
        await _dbContext.NotificationHistories.AddAsync(notificationHistory, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

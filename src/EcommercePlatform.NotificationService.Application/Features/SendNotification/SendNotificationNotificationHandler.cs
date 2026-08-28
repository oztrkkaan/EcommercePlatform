using EcommercePlatform.NotificationService.Application.Abstractions;
using EcommercePlatform.NotificationService.Application.Abstractions.Repositories;
using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.NotificationService.Application.Features.SendNotification;

public sealed class SendNotificationNotificationHandler
    : INotificationHandler<SendNotificationNotification>
{
    private readonly ISendNotificationSenderFactory _senderFactory;
    private readonly INotificationHistoryRepository _historyRepository;
    private readonly ILogger<SendNotificationNotificationHandler> _logger;

    public SendNotificationNotificationHandler(
        ISendNotificationSenderFactory senderFactory,
        INotificationHistoryRepository historyRepository,
        ILogger<SendNotificationNotificationHandler> logger)
    {
        _senderFactory = senderFactory;
        _historyRepository = historyRepository;
        _logger = logger;
    }

    public async Task Handle(SendNotificationNotification notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Handling SendNotificationNotification. Type: {Type}, Receiver: {Receiver}",
            notification.Type, notification.Receiver);

        var sender = _senderFactory.GetSender(notification.Type);
        
        await sender.SendAsync(notification.Receiver, notification.Content, cancellationToken);

        var history = new NotificationHistory
        {
            Type = notification.Type,
            Content = notification.Content,
            Receiver = notification.Receiver,
            CreatedAt = DateTime.UtcNow
        };

        await _historyRepository.AddAsync(history, cancellationToken);
        await _historyRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Notification sent and history saved. Type: {Type}, Receiver: {Receiver}",
            notification.Type, notification.Receiver);
    }
}

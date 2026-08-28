using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;

namespace EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories
{
    public class NotificationHistory
    {
        public int Id { get; set; }
        public NotificationType Type { get; set; }
        public string Content { get; set; } = null!;
        public string Receiver { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}

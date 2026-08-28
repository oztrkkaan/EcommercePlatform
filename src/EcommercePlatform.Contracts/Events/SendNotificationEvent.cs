
namespace EcommercePlatform.Contracts.Events;

public class SendNotificationEvent
{
    public int Id { get; set; }
    public NotificationType Type { get; set; }
    public string Content { get; set; } = null!;
    public string Receiver { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public enum NotificationType
{
    None = 0,
    Email = 1,
    SMS = 2,
}


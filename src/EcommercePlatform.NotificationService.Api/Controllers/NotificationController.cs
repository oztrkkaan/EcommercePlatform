using EcommercePlatform.NotificationService.Application.Features.SendNotification;
using EcommercePlatform.NotificationService.Domain.Entities.NotificationHistories.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommercePlatform.NotificationService.Api.Controllers;

[Route("api/notification")]
[ApiController]
public class NotificationController : ControllerBase
{
    private readonly IPublisher _publisher;

    public NotificationController(IPublisher publisher)
    {
        _publisher = publisher;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendNotificationAsync(
        [FromBody] SendNotificationRequest request,
        CancellationToken cancellationToken)
    {
        await _publisher.Publish(
            new SendNotificationNotification(request.Type, request.Content, request.Receiver),
            cancellationToken);

        return Accepted();
    }
}

public record SendNotificationRequest(
    NotificationType Type,
    string Content,
    string Receiver);

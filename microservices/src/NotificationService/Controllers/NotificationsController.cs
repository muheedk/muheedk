using Microsoft.AspNetCore.Mvc;
using NotificationService.Models;
using NotificationService.Services;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Notification>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _notificationService.GetNotificationsAsync();
        return Ok(notifications);
    }

    [HttpGet("order/{orderId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<Notification>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByOrder(Guid orderId)
    {
        var notifications = await _notificationService.GetNotificationsByOrderAsync(orderId);
        return Ok(notifications);
    }
}

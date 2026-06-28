using System.Collections.Concurrent;
using NotificationService.Models;

namespace NotificationService.Services;

public class NotificationService : INotificationService
{
    private static readonly ConcurrentBag<Notification> Notifications = new();
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderConfirmationAsync(Guid orderId, Guid customerId, decimal totalAmount)
    {
        var notification = new Notification
        {
            OrderId = orderId,
            CustomerId = customerId,
            Channel = "Email",
            Subject = $"Order Confirmed - {orderId}",
            Body = $"Your order for ${totalAmount:F2} has been confirmed and is being processed.",
            Status = NotificationStatus.Sent,
            SentAt = DateTime.UtcNow
        };

        Notifications.Add(notification);
        _logger.LogInformation(
            "Order confirmation sent for {OrderId} to customer {CustomerId}",
            orderId, customerId);

        return Task.CompletedTask;
    }

    public Task SendOrderFailureNotificationAsync(Guid orderId, Guid customerId, string reason)
    {
        var notification = new Notification
        {
            OrderId = orderId,
            CustomerId = customerId,
            Channel = "Email",
            Subject = $"Order Failed - {orderId}",
            Body = $"Your order could not be processed. Reason: {reason}",
            Status = NotificationStatus.Sent,
            SentAt = DateTime.UtcNow
        };

        Notifications.Add(notification);
        _logger.LogWarning(
            "Order failure notification sent for {OrderId}. Reason: {Reason}",
            orderId, reason);

        return Task.CompletedTask;
    }

    public Task<IEnumerable<Notification>> GetNotificationsAsync()
    {
        return Task.FromResult(Notifications.AsEnumerable());
    }

    public Task<IEnumerable<Notification>> GetNotificationsByOrderAsync(Guid orderId)
    {
        return Task.FromResult(Notifications.Where(n => n.OrderId == orderId));
    }
}

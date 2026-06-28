using NotificationService.Models;

namespace NotificationService.Services;

public interface INotificationService
{
    Task SendOrderConfirmationAsync(Guid orderId, Guid customerId, decimal totalAmount);
    Task SendOrderFailureNotificationAsync(Guid orderId, Guid customerId, string reason);
    Task<IEnumerable<Notification>> GetNotificationsAsync();
    Task<IEnumerable<Notification>> GetNotificationsByOrderAsync(Guid orderId);
}

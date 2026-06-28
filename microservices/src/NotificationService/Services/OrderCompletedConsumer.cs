using Shared.Events;
using Shared.Kafka;

namespace NotificationService.Services;

public class OrderCompletedConsumer : BackgroundService
{
    private readonly IKafkaConsumer _consumer;
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderCompletedConsumer> _logger;

    public OrderCompletedConsumer(
        IKafkaConsumer consumer,
        INotificationService notificationService,
        ILogger<OrderCompletedConsumer> logger)
    {
        _consumer = consumer;
        _notificationService = notificationService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderCompletedConsumer started, listening on {Topic}",
            KafkaTopics.OrderCompleted);

        await _consumer.ConsumeAsync<OrderCompletedEvent>(
            KafkaTopics.OrderCompleted,
            async (completedEvent) => await ProcessCompletedOrderAsync(completedEvent),
            stoppingToken);
    }

    private async Task ProcessCompletedOrderAsync(OrderCompletedEvent completedEvent)
    {
        _logger.LogInformation("Processing completed order {OrderId} with status {Status}",
            completedEvent.OrderId, completedEvent.Status);

        switch (completedEvent.Status)
        {
            case OrderStatus.Confirmed:
                await _notificationService.SendOrderConfirmationAsync(
                    completedEvent.OrderId,
                    completedEvent.CustomerId,
                    completedEvent.TotalAmount);
                break;

            case OrderStatus.Failed:
                await _notificationService.SendOrderFailureNotificationAsync(
                    completedEvent.OrderId,
                    completedEvent.CustomerId,
                    "Insufficient inventory");
                break;

            case OrderStatus.PartiallyFulfilled:
                await _notificationService.SendOrderConfirmationAsync(
                    completedEvent.OrderId,
                    completedEvent.CustomerId,
                    completedEvent.TotalAmount);
                break;
        }
    }
}

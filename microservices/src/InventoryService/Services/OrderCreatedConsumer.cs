using Shared.Events;
using Shared.Kafka;

namespace InventoryService.Services;

public class OrderCreatedConsumer : BackgroundService
{
    private readonly IKafkaConsumer _consumer;
    private readonly IKafkaProducer _producer;
    private readonly IInventoryRepository _repository;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(
        IKafkaConsumer consumer,
        IKafkaProducer producer,
        IInventoryRepository repository,
        ILogger<OrderCreatedConsumer> logger)
    {
        _consumer = consumer;
        _producer = producer;
        _repository = repository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderCreatedConsumer started, listening on {Topic}", KafkaTopics.OrderCreated);

        await _consumer.ConsumeAsync<OrderCreatedEvent>(
            KafkaTopics.OrderCreated,
            async (orderEvent) => await ProcessOrderAsync(orderEvent),
            stoppingToken);
    }

    private async Task ProcessOrderAsync(OrderCreatedEvent orderEvent)
    {
        _logger.LogInformation("Processing order {OrderId} with {ItemCount} items",
            orderEvent.OrderId, orderEvent.Items.Count);

        var allReserved = true;

        foreach (var item in orderEvent.Items)
        {
            var reserved = await _repository.ReserveStockAsync(item.ProductId, item.Quantity);

            var reservedEvent = new InventoryReservedEvent
            {
                OrderId = orderEvent.OrderId,
                ProductId = item.ProductId,
                QuantityReserved = item.Quantity,
                IsSuccessful = reserved,
                FailureReason = reserved ? null : "Insufficient stock"
            };

            await _producer.ProduceAsync(
                KafkaTopics.InventoryReserved,
                orderEvent.OrderId.ToString(),
                reservedEvent);

            if (!reserved) allReserved = false;
        }

        // Publish order completion event
        var completedEvent = new OrderCompletedEvent
        {
            OrderId = orderEvent.OrderId,
            CustomerId = orderEvent.CustomerId,
            TotalAmount = orderEvent.TotalAmount,
            Status = allReserved ? OrderStatus.Confirmed : OrderStatus.Failed
        };

        await _producer.ProduceAsync(
            KafkaTopics.OrderCompleted,
            orderEvent.OrderId.ToString(),
            completedEvent);

        _logger.LogInformation("Order {OrderId} processing complete. Status: {Status}",
            orderEvent.OrderId, completedEvent.Status);
    }
}

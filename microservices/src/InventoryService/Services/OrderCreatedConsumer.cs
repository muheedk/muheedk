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

        var reservedItems = new List<(Guid ProductId, int Quantity)>();
        var failedItems = new List<(Guid ProductId, string Reason)>();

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

            if (reserved)
                reservedItems.Add((item.ProductId, item.Quantity));
            else
                failedItems.Add((item.ProductId, "Insufficient stock"));
        }

        // Determine order status
        OrderStatus status;
        if (failedItems.Count == 0)
        {
            status = OrderStatus.Confirmed;
        }
        else if (reservedItems.Count == 0)
        {
            status = OrderStatus.Failed;
        }
        else
        {
            // Partial failure: rollback all reserved items (compensating transaction)
            status = OrderStatus.Failed;
            foreach (var (productId, quantity) in reservedItems)
            {
                await _repository.ReleaseStockAsync(productId, quantity);
                _logger.LogInformation(
                    "Rolled back reservation of {Quantity} units for product {ProductId} (order {OrderId})",
                    quantity, productId, orderEvent.OrderId);
            }
        }

        var completedEvent = new OrderCompletedEvent
        {
            OrderId = orderEvent.OrderId,
            CustomerId = orderEvent.CustomerId,
            CustomerEmail = orderEvent.CustomerEmail,
            TotalAmount = orderEvent.TotalAmount,
            Status = status
        };

        await _producer.ProduceAsync(
            KafkaTopics.OrderCompleted,
            orderEvent.OrderId.ToString(),
            completedEvent);

        _logger.LogInformation("Order {OrderId} processing complete. Status: {Status}",
            orderEvent.OrderId, completedEvent.Status);
    }
}

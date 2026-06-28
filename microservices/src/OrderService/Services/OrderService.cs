using System.Collections.Concurrent;
using OrderService.Models;
using Shared.Events;
using Shared.Kafka;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private static readonly ConcurrentDictionary<Guid, OrderResponse> Orders = new();
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IKafkaProducer kafkaProducer, ILogger<OrderService> logger)
    {
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var orderId = Guid.NewGuid();
        var totalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);

        var response = new OrderResponse
        {
            OrderId = orderId,
            CustomerId = request.CustomerId,
            TotalAmount = totalAmount,
            Status = "Created",
            CreatedAt = DateTime.UtcNow
        };

        Orders[orderId] = response;

        // Publish OrderCreated event to Kafka
        var orderEvent = new OrderCreatedEvent
        {
            OrderId = orderId,
            CustomerId = request.CustomerId,
            CustomerEmail = request.CustomerEmail,
            TotalAmount = totalAmount,
            Items = request.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        await _kafkaProducer.ProduceAsync(
            KafkaTopics.OrderCreated,
            orderId.ToString(),
            orderEvent);

        _logger.LogInformation("Order {OrderId} created and event published", orderId);
        return response;
    }

    public Task<OrderResponse?> GetOrderAsync(Guid orderId)
    {
        Orders.TryGetValue(orderId, out var order);
        return Task.FromResult(order);
    }

    public Task<IEnumerable<OrderResponse>> GetAllOrdersAsync()
    {
        return Task.FromResult(Orders.Values.AsEnumerable());
    }
}

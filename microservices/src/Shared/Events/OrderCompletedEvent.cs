namespace Shared.Events;

public record OrderCompletedEvent
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerEmail { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public OrderStatus Status { get; init; }
    public DateTime CompletedAt { get; init; } = DateTime.UtcNow;
}

public enum OrderStatus
{
    Confirmed,
    Failed,
    PartiallyFulfilled
}

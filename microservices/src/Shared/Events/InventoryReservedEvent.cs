namespace Shared.Events;

public record InventoryReservedEvent
{
    public Guid OrderId { get; init; }
    public Guid ProductId { get; init; }
    public int QuantityReserved { get; init; }
    public bool IsSuccessful { get; init; }
    public string? FailureReason { get; init; }
    public DateTime ReservedAt { get; init; } = DateTime.UtcNow;
}

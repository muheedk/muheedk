namespace OrderService.Models;

public record OrderResponse
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = "Created";
    public DateTime CreatedAt { get; init; }
}

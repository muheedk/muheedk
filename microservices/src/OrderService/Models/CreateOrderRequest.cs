namespace OrderService.Models;

public record CreateOrderRequest
{
    public Guid CustomerId { get; init; }
    public string CustomerEmail { get; init; } = string.Empty;
    public List<OrderItemRequest> Items { get; init; } = new();
}

public record OrderItemRequest
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

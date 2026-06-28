namespace InventoryService.Models;

public class InventoryItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantityAvailable { get; set; }
    public int QuantityReserved { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}

public record UpdateInventoryRequest
{
    public int Quantity { get; init; }
}

public record InventoryResponse
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int QuantityAvailable { get; init; }
    public int QuantityReserved { get; init; }
}

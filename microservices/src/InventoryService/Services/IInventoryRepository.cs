using InventoryService.Models;

namespace InventoryService.Services;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByProductIdAsync(Guid productId);
    Task<IEnumerable<InventoryItem>> GetAllAsync();
    Task UpsertAsync(InventoryItem item);
    Task<bool> ReserveStockAsync(Guid productId, int quantity);
    Task<bool> ReleaseStockAsync(Guid productId, int quantity);
}

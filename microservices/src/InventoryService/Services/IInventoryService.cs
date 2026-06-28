using InventoryService.Models;

namespace InventoryService.Services;

public interface IInventoryService
{
    Task<InventoryResponse?> GetInventoryAsync(Guid productId);
    Task<IEnumerable<InventoryResponse>> GetAllInventoryAsync();
    Task<bool> ReserveStockAsync(Guid productId, int quantity);
    Task UpdateStockAsync(Guid productId, int quantity);
}

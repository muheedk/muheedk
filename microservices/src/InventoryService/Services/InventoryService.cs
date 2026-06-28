using InventoryService.Models;

namespace InventoryService.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(IInventoryRepository repository, ILogger<InventoryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<InventoryResponse?> GetInventoryAsync(Guid productId)
    {
        var item = await _repository.GetByProductIdAsync(productId);
        if (item == null) return null;

        return new InventoryResponse
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            QuantityAvailable = item.QuantityAvailable,
            QuantityReserved = item.QuantityReserved
        };
    }

    public async Task<IEnumerable<InventoryResponse>> GetAllInventoryAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(i => new InventoryResponse
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            QuantityAvailable = i.QuantityAvailable,
            QuantityReserved = i.QuantityReserved
        });
    }

    public async Task<bool> ReserveStockAsync(Guid productId, int quantity)
    {
        var result = await _repository.ReserveStockAsync(productId, quantity);
        _logger.LogInformation(
            "Stock reservation for {ProductId}: quantity={Quantity}, success={Result}",
            productId, quantity, result);
        return result;
    }

    public async Task UpdateStockAsync(Guid productId, int quantity)
    {
        var item = await _repository.GetByProductIdAsync(productId);
        if (item != null)
        {
            item.QuantityAvailable = quantity;
            item.LastUpdated = DateTime.UtcNow;
            await _repository.UpsertAsync(item);
        }
    }
}

using System.Collections.Concurrent;
using InventoryService.Models;

namespace InventoryService.Services;

public class InMemoryInventoryRepository : IInventoryRepository
{
    private readonly ConcurrentDictionary<Guid, InventoryItem> _inventory = new();
    private readonly ConcurrentDictionary<Guid, object> _locks = new();

    public InMemoryInventoryRepository()
    {
        // Seed some sample inventory
        var products = new[]
        {
            new InventoryItem { ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"), ProductName = "Laptop", QuantityAvailable = 50 },
            new InventoryItem { ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"), ProductName = "Mouse", QuantityAvailable = 200 },
            new InventoryItem { ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"), ProductName = "Keyboard", QuantityAvailable = 150 },
            new InventoryItem { ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ProductName = "Monitor", QuantityAvailable = 30 },
        };

        foreach (var product in products)
        {
            _inventory[product.ProductId] = product;
            _locks[product.ProductId] = new object();
        }
    }

    public Task<InventoryItem?> GetByProductIdAsync(Guid productId)
    {
        _inventory.TryGetValue(productId, out var item);
        return Task.FromResult(item);
    }

    public Task<IEnumerable<InventoryItem>> GetAllAsync()
    {
        return Task.FromResult(_inventory.Values.AsEnumerable());
    }

    public Task UpsertAsync(InventoryItem item)
    {
        var lockObj = _locks.GetOrAdd(item.ProductId, _ => new object());

        lock (lockObj)
        {
            _inventory[item.ProductId] = item;
        }

        return Task.CompletedTask;
    }

    public Task<bool> ReserveStockAsync(Guid productId, int quantity)
    {
        if (quantity <= 0)
            return Task.FromResult(false);

        if (!_inventory.TryGetValue(productId, out var item))
            return Task.FromResult(false);

        var lockObj = _locks.GetOrAdd(productId, _ => new object());

        lock (lockObj)
        {
            if (item.QuantityAvailable < quantity)
                return Task.FromResult(false);

            item.QuantityAvailable -= quantity;
            item.QuantityReserved += quantity;
            item.LastUpdated = DateTime.UtcNow;
        }

        return Task.FromResult(true);
    }

    public Task<bool> ReleaseStockAsync(Guid productId, int quantity)
    {
        if (quantity <= 0)
            return Task.FromResult(false);

        if (!_inventory.TryGetValue(productId, out var item))
            return Task.FromResult(false);

        var lockObj = _locks.GetOrAdd(productId, _ => new object());

        lock (lockObj)
        {
            if (item.QuantityReserved < quantity)
                return Task.FromResult(false);

            item.QuantityAvailable += quantity;
            item.QuantityReserved -= quantity;
            item.LastUpdated = DateTime.UtcNow;
        }

        return Task.FromResult(true);
    }
}

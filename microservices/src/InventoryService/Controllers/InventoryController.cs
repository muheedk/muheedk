using InventoryService.Models;
using InventoryService.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(IInventoryService inventoryService, ILogger<InventoryController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<InventoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var inventory = await _inventoryService.GetAllInventoryAsync();
        return Ok(inventory);
    }

    [HttpGet("{productId:guid}")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProductId(Guid productId)
    {
        var item = await _inventoryService.GetInventoryAsync(productId);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPut("{productId:guid}/stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStock(Guid productId, [FromBody] UpdateInventoryRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest(new { error = "Quantity must be a positive integer." });

        await _inventoryService.UpdateStockAsync(productId, request.Quantity);
        return NoContent();
    }
}

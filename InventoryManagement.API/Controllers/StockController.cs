using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly StockService _service;

        public StockController(StockService service)
        {
            _service = service;
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var stock = await _service.GetByProductIdAsync(productId);
            if (stock == null) return NotFound();
            return Ok(stock);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStock(UpdateStockDto dto)
        {
            await _service.UpdateStockAsync(dto);
            return Ok("Stock updated successfully.");
        }

        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStockItems()
        {
            var items = await _service.GetLowStockItemsAsync();
            return Ok(items);
        }
    }
}
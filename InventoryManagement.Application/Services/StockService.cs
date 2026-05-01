using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;

namespace InventoryManagement.Application.Services
{
    public class StockService
    {
        private readonly IStockRepository _repo;
        private readonly IStockNotifier _notifier;

        public StockService(IStockRepository repo, IStockNotifier notifier)
        {
            _repo = repo;
            _notifier = notifier;
        }

        public async Task<StockDto?> GetByProductIdAsync(int productId)
        {
            var stock = await _repo.GetByProductIdAsync(productId);
            
            if (stock == null) return null;
            
            return new StockDto
            {
                ProductId = stock.ProductId,
                ProductName = stock.Product?.Name ?? string.Empty,
                Quantity = stock.Quantity,
                LowStockThreshold = stock.LowStockThreshold,
                IsLowStock = stock.IsLowStock
            };
        }

        public async Task UpdateStockAsync(UpdateStockDto dto)
        {
            await _repo.UpdateStockAsync(dto.ProductId, dto.Quantity);

            var stock = await _repo.GetByProductIdAsync(dto.ProductId);
            if(stock != null && stock.IsLowStock)
            {
                await _notifier.NotifyLowStockAsync(
                    stock.Product?.Name ?? "Unknown", 
                    stock.Quantity);
            }
        }

        public async Task<List<StockDto>> GetLowStockItemsAsync()
        {
            var items = await _repo.GetLowStockItemsAsync();
            
            return items.Select(s => new StockDto
            {
                ProductId = s.ProductId,
                ProductName = s.Product?.Name ?? string.Empty,
                Quantity = s.Quantity,
                LowStockThreshold = s.LowStockThreshold,
                IsLowStock = s.IsLowStock
            }).ToList();
        }
    }
}
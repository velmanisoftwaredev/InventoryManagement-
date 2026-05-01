using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces
{
    public interface IStockRepository
    {
        Task<Stock?> GetByProductIdAsync(int productId);
        Task UpdateStockAsync(int productId, int quantity);
        Task<List<Stock>> GetLowStockItemsAsync();
    }
}

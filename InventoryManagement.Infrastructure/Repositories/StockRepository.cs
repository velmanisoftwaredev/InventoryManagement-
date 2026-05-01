using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Stock?> GetByProductIdAsync(int productId)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .FirstOrDefaultAsync(s => s.ProductId == productId);
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == productId);

            if (stock == null)
            {
                stock = new Stock
                {
                    ProductId = productId,
                    Quantity = quantity
                };
                await _context.Stocks.AddAsync(stock);
            }
            else
            {
                stock.Quantity = quantity;
                stock.UpdatedAt = DateTime.UtcNow;
                _context.Stocks.Update(stock);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<Stock>> GetLowStockItemsAsync()
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Where(s => s.Quantity <= s.LowStockThreshold)
                .ToListAsync();
        }
    }
}
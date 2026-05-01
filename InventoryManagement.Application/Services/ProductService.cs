using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IStockRepository _stockRepo;

        public ProductService(
            IProductRepository productRepo,
            IStockRepository stockRepo)
        {
            _productRepo = productRepo;
            _stockRepo = stockRepo;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _productRepo.GetAllAsync();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category?.Name ?? string.Empty,
                StockQuantity = p.Stock?.Quantity ?? 0,
                IsLowStock = p.Stock?.IsLowStock ?? false
            }).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p = await _productRepo.GetByIdAsync(id);

            if (p == null) return null;

            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category?.Name ?? string.Empty,
                StockQuantity = p.Stock?.Quantity ?? 0,
                IsLowStock = p.Stock?.IsLowStock ?? false
            };
        }

        public async Task AddAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };
            
            await _productRepo.AddAsync(product);
            await _stockRepo.UpdateStockAsync(product.Id, dto.InitialStock);
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(id);
            
            if (product == null) return;
            
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;
            product.UpdatedAt = DateTime.UtcNow;
            
            await _productRepo.UpdateAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            await _productRepo.DeleteAsync(id);
        }
    }
}

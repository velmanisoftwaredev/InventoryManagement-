using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using Moq;

namespace InventoryManagement.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<IStockRepository> _stockRepoMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _productRepoMock = new Mock<IProductRepository>();
            _stockRepoMock = new Mock<IStockRepository>();

            _service = new ProductService(
                _productRepoMock.Object,
                _stockRepoMock.Object
                );
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProducts()
        {
            //Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 55000,
                    Category = new Category { Name = "Electronics" },
                    Stock = new Stock { Quantity = 10, LowStockThreshold = 5 }
                },
                new Product
                {
                    Id = 2,
                    Name = "Mouse",
                    Price = 500,
                    Category = new Category { Name = "Electronics" },
                    Stock = new Stock { Quantity = 3, LowStockThreshold = 5 }
                }
            };

            _productRepoMock
                .Setup(r=>r.GetAllAsync())
                .ReturnsAsync(products);

            //Act
            var result = await _service.GetAllAsync();

            //Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Laptop", result[0].Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenProductNotFound()
        {
            //Arrange
            _productRepoMock
                .Setup(r=>r.GetByIdAsync(99))
                .ReturnsAsync((Product?)null);

            //Act
            var result = await _service.GetByIdAsync(99);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ShouldCallRepository_Once()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                Name = "Keyboard",
                Price = 1500,
                CategoryId = 1,
                InitialStock = 20
            };

            // Act
            await _service.AddAsync(dto);

            // Assert
            _productRepoMock.Verify(
                r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository_Once()
        {
            // Act
            await _service.DeleteAsync(1);

            // Assert
            _productRepoMock.Verify(
                r => r.DeleteAsync(1), Times.Once);
        }
    }
}

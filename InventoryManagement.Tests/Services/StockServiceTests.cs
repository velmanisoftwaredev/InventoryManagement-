using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using Moq;

namespace InventoryManagement.Tests.Services
{
    public class StockServiceTests
    {
        private readonly Mock<IStockRepository> _stockRepoMock;
        private readonly Mock<IStockNotifier> _notifierMock;
        private readonly StockService _service;

        public StockServiceTests()
        {
            _stockRepoMock = new Mock<IStockRepository>();
            _notifierMock = new Mock<IStockNotifier>();
            _service = new StockService(
                _stockRepoMock.Object,
                _notifierMock.Object);
        }

        [Fact]
        public async Task UpdateStockAsync_ShouldNotifyLowStock_WhenBelowThreshold()
        {
            // Arrange
            var dto = new UpdateStockDto { ProductId = 1, Quantity = 3 };
            var stock = new Stock
            {
                ProductId = 1,
                Quantity = 3,
                LowStockThreshold = 10,
                Product = new Product { Name = "Laptop" }
            };

            _stockRepoMock
                .Setup(r => r.GetByProductIdAsync(1))
                .ReturnsAsync(stock);

            // Act
            await _service.UpdateStockAsync(dto);

            // Assert — notifier should be called
            _notifierMock.Verify(
                n => n.NotifyLowStockAsync("Laptop", 3), Times.Once);
        }

        [Fact]
        public async Task UpdateStockAsync_ShouldNotNotify_WhenStockIsNormal()
        {
            // Arrange
            var dto = new UpdateStockDto { ProductId = 1, Quantity = 50 };
            var stock = new Stock
            {
                ProductId = 1,
                Quantity = 50,
                LowStockThreshold = 10,
                Product = new Product { Name = "Laptop" }
            };

            _stockRepoMock
                .Setup(r => r.GetByProductIdAsync(1))
                .ReturnsAsync(stock);

            // Act
            await _service.UpdateStockAsync(dto);

            // Assert — notifier should NOT be called
            _notifierMock.Verify(
                n => n.NotifyLowStockAsync(
                    It.IsAny<string>(),
                    It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLowStockItemsAsync_ShouldReturnOnlyLowStockItems()
        {
            // Arrange
            var stocks = new List<Stock>
            {
                new Stock
                {
                    ProductId = 1,
                    Quantity = 3,
                    LowStockThreshold = 10,
                    Product = new Product { Name = "Laptop" }
                }
            };

            _stockRepoMock
                .Setup(r => r.GetLowStockItemsAsync())
                .ReturnsAsync(stocks);

            // Act
            var result = await _service.GetLowStockItemsAsync();

            // Assert
            Assert.Single(result);
            Assert.True(result[0].IsLowStock);
        }
    }
}
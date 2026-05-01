using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using Moq;

namespace InventoryManagement.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repoMock;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _repoMock = new Mock<ICategoryRepository>();
            _service = new CategoryService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Furniture" }
            };

            _repoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(categories);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Electronics", result[0].Name);
        }

        [Fact]
        public async Task AddAsync_ShouldCallRepository_Once()
        {
            // Arrange
            var dto = new CreateCategoryDto { Name = "Electronics" };

            // Act
            await _service.AddAsync(dto);

            // Assert
            _repoMock.Verify(
                r => r.AddAsync(It.IsAny<Category>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository_WithCorrectId()
        {
            // Act
            await _service.DeleteAsync(1);

            // Assert
            _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }
    }
}
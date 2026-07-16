using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;

namespace Application.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Product>> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ICurrentUserService> _mockCurrentUserService;
        private readonly Mock<IDateTimeProvider> _mockDateTimeProvider;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IRepository<Product>>();
            _mockMapper = new Mock<IMapper>();
            _mockCurrentUserService = new Mock<ICurrentUserService>();
            _mockDateTimeProvider = new Mock<IDateTimeProvider>();

            _mockUow.Setup(x => x.Repository<Product>()).Returns(_mockRepo.Object);

            _service = new ProductService(
                _mockUow.Object,
                _mockMapper.Object,
                _mockCurrentUserService.Object,
                _mockDateTimeProvider.Object);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductExists_ReturnsProductDto()
        {
            // Arrange
            var productId = 1;
            var productList = new List<Product>
            {
                new Product { Id = productId, ProductName = "Test Product", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow }
            }.AsQueryable();

            _mockRepo.Setup(r => r.GetQueryable()).Returns(productList);
            _mockMapper.Setup(m => m.Map<ProductDto>(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = productId, ProductName = "Test Product" });

            // Act
            var result = await _service.GetProductByIdAsync(productId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            Assert.Equal("Test Product", result.ProductName);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            // Arrange
            var productList = new List<Product>().AsQueryable();
            _mockRepo.Setup(r => r.GetQueryable()).Returns(productList);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => 
                _service.GetProductByIdAsync(999, CancellationToken.None));
        }
    }
}

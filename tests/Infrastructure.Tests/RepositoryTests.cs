using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;

namespace Infrastructure.Tests
{
    public class RepositoryTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<ApplicationDbContext> _contextOptions;
        private readonly ApplicationDbContext _context;
        private readonly Repository<Product> _productRepo;

        public RepositoryTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ApplicationDbContext(_contextOptions);
            _context.Database.EnsureCreated();

            _productRepo = new Repository<Product>(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task AddAsync_AddsProductToDatabase()
        {
            // Arrange
            var product = new Product { ProductName = "Tablet", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow };

            // Act
            await _productRepo.AddAsync(product);
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.Products.FindAsync(product.Id);
            Assert.NotNull(result);
            Assert.Equal("Tablet", result.ProductName);
        }

        [Fact]
        public async Task GetPagedAsync_PaginatesResults()
        {
            // Arrange
            _context.Products.AddRange(new[]
            {
                new Product { ProductName = "A", CreatedBy = "System", CreatedOn = DateTime.UtcNow },
                new Product { ProductName = "B", CreatedBy = "System", CreatedOn = DateTime.UtcNow },
                new Product { ProductName = "C", CreatedBy = "System", CreatedOn = DateTime.UtcNow }
            });
            await _context.SaveChangesAsync();

            // Act
            var result = await _productRepo.GetPagedAsync(pageNumber: 2, pageSize: 2, orderBy: q => q.OrderBy(x => x.ProductName));

            // Assert
            Assert.Single(result);
            Assert.Equal("C", result.First().ProductName);
        }
    }
}

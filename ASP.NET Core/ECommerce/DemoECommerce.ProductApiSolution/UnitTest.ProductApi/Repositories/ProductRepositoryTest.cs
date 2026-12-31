using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
using ProductApi.Infrastructure.Repositories;
using System.Linq.Expressions;

namespace UnitTest.ProductApi.Repositories
{
    public sealed class ProductRepositoryTest : IDisposable
    {
        private readonly ProductDbContext _db;
        private readonly ProductRepository productRepository;
        public ProductRepositoryTest()
        {
            var options = new DbContextOptionsBuilder<ProductDbContext>()
                .UseInMemoryDatabase(databaseName: $"ProductDb-{Guid.NewGuid()}")
                .Options;

            _db = new ProductDbContext(options);
            productRepository = new ProductRepository(_db);
        }

        public void Dispose()
        {
            _db.Dispose();
            GC.SuppressFinalize(this);
        }

        // CREATE PRODUCT
        [Fact]
        public async Task CreateAsync_WhenProductAlreadyExists_ReturnErrorResponse()
        {
            // Arrange
            var existingProduct = new Product() { Name = "ExistingProduct" };
            _db.Products.Add(existingProduct);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            var response = await productRepository.CreateAsync(existingProduct);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeFalse();
            response.Message.Should().Be($"{existingProduct.Name} already added");
        }

        [Fact]
        public async Task CreateAsync_WhenProductDoesNotExist_AddProductAndReturnSuccessResponse()
        {
            // Arrange
            var product = new Product() { Name = "New Product" };

            // Act
            var response = await productRepository.CreateAsync(product);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeTrue();
            response.Message.Should().Be($"{product.Name} added to databse successfully");
        }

        // DELETE PRODUCT
        [Fact]
        public async Task DeleteAsync_WhenProductIsFound_ReturnSuccessResponse()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "ExistingProduct", Price = 78.67m, Quantity = 5 };
            _db.Products.Add(product);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            var response = await productRepository.DeleteAsync(product);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeTrue();
            response.Message.Should().Be($"{product.Name} is deleted successfully");
        }

        [Fact]
        public async Task DeleteAsync_WhenProductIsNotFound_ReturnNotFoundResponse()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "NonExisting Product", Price = 78.67m, Quantity = 5 };

            // Act
            var response = await productRepository.DeleteAsync(product);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeFalse();
            response.Message.Should().Be($"{product.Name} not found");
        }
        

        // GET PRODUCT BY ID
        [Fact]
        public async Task FindByIdAsync_WhenProductIsFound_ReturnProduct()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "ExistingProduct", Price = 78.67m, Quantity = 5 };
            _db.Products.Add(product);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            var result = await productRepository.FindByIdAsync(product.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("ExistingProduct");
        }

        [Fact]
        public async Task FindByIdAsync_WhenProductIsNotFound_ReturnNull()
        {
            // Arrange
            // var product = new Product() { Id = 1, Name = "ExistingProduct", Price = 78.67m, Quantity = 5 };

            // Act
            // var result = await productRepository.FindByIdAsync(product.Id);
            var result = await productRepository.FindByIdAsync(99);

            // Assert
            result.Should().BeNull();
        }

        // GET ALL PRODUCTS
        [Fact]
        public async Task GetAllAsync_WhenProductsAreFound_ReturnProducts() 
        {
            // Arrange
            var products = new List<Product>()
            {
                new() { Id = 1, Name = "Product 1" },
                new() { Id = 2, Name = "Product 2" },
            };

            _db.Products.AddRange(products);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            var result = await productRepository.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Count().Should().Be(2);
            result.Should().Contain(p => p.Name == "Product 1");
            result.Should().Contain(p => p.Name == "Product 2");
        }

        [Fact]
        public async Task GetAllAsync_WhenNoProductsAreFound_ReturnEmptyCollection()
        {
            // Arrange

            // Act
            var result = await productRepository.GetAllAsync();

            // Assert
            result.Should().BeEmpty();
        }

        // GET BY ANY TYPE (INT, STRING, BOOL ETC..)
        [Fact]
        public async Task GetByAsync_WhenProductIsFound_ReturnProduct()
        {
            // Arrange
            var products = new List<Product>()
            {
                new() { Id = 1, Name = "Product 1" },
                new() { Id = 2, Name = "Product 2" },
            };

            _db.Products.AddRange(products);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
            Expression<Func<Product, bool>> predicate = p => p.Name == "Product 1";

            // Act
            var result = await productRepository.GetByAsync(predicate);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Product 1");
        }

        [Fact]
        public async Task GetByAsync_WhenProductIsNotFound_ReturnNull()
        {
            // Arrange
            Expression<Func<Product, bool>> predicate = p => p.Name == "Product 1";

            // Act
            var result = await productRepository.GetByAsync(predicate);

            // Assert
            result.Should().BeNull();
        }

        // UPDATE PRODUCT
        [Fact]
        public async Task UpdateAsync_WhenProductIsNotFound_ReturnNotFoundResponse()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "Product 1", Price = 78.67m, Quantity = 5 };

            // Act
            var response = await productRepository.UpdateAsync(product);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeFalse();
            response.Message.Should().Be($"{product.Name} not found");
        }

        [Fact]
        public async Task UpdateAsync_WhenProductIsUpdatedSuccessfully_ReturnSuccessResponse()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "Product 1", Price = 78.67m, Quantity = 5 };
            _db.Products.Add(product);
            await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            var response = await productRepository.UpdateAsync(product);

            // Assert
            response.Should().NotBeNull();
            response.Flag.Should().BeTrue();
            response.Message.Should().Be($"{product.Name} is updated successfully");
        }
    }
}

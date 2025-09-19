using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using u23642324_HW01_API.Controllers;
using u23642324_HW01_API.Models;
using u23642324_HW01_API.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ProductAPI.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _controller = new ProductsController(_mockContext.Object);
        }

        // Test: Retrieve all products
        [Fact]
        public async Task GetProducts_ReturnsAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Bike A", Price = 500, Description = "Lightweight road bike" },
                new Product { Id = 2, Name = "Bike B", Price = 700, Description = "Durable mountain bike" }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Product>>();
            mockSet.As<IQueryable<Product>>().Setup(m => m.Provider).Returns(products.Provider);
            mockSet.As<IQueryable<Product>>().Setup(m => m.Expression).Returns(products.Expression);
            mockSet.As<IQueryable<Product>>().Setup(m => m.ElementType).Returns(products.ElementType);
            mockSet.As<IQueryable<Product>>().Setup(m => m.GetEnumerator()).Returns(products.GetEnumerator());

            _mockContext.Setup(c => c.Products).Returns(mockSet.Object);

            // Act
            var result = await _controller.GetProducts();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Product>>>(result);
            var returnValue = Assert.IsType<List<Product>>(actionResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        // Test: Retrieve a product by ID (Product Found)
        [Fact]
        public async Task GetProductById_ReturnsProduct_WhenProductExists()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Bike A", Price = 500, Description = "Lightweight road bike" };

            var mockSet = new Mock<DbSet<Product>>();
            mockSet.Setup(m => m.FindAsync(1)).ReturnsAsync(product);

            _mockContext.Setup(c => c.Products).Returns(mockSet.Object);

            // Act
            var result = await _controller.GetProductById(1);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Product>>(result);
            var returnValue = Assert.IsType<Product>(actionResult.Value);
            Assert.Equal("Bike A", returnValue.Name);
        }

        // Test: Retrieve a product by ID (Product Not Found)
        [Fact]
        public async Task GetProductById_ReturnsNotFound_WhenProductDoesNotExist()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Product>>();
            _ = mockSet.Setup(m => m.FindAsync(1)).ReturnsAsync((Product)null);

            _mockContext.Setup(c => c.Products).Returns(mockSet.Object);

            // Act
            var result = await _controller.GetProductById(1);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Product>>(result);
            Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        }
    }
}

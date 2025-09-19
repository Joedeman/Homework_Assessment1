using Microsoft.AspNetCore.Mvc;
using Moq;
using u23642324_HW01_API.Controllers;
using u23642324_HW01_API.Models;
using u23642324_HW01_API.Repositories;

namespace ProductTests.Controller
{
    public class ProductControllerTest
    {

        [Fact]
        public async Task GetAllProducts_ReturnsOkAndNotNull()
        {
            // Arrange
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetAllProducts())
                .ReturnsAsync(new List<Product>()); // Returning an empty list

            var controller = new ProductsController(mockRepo.Object);

            // Act
            var result = await controller.GetAllProducts();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Product>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result); // Extract OkObjectResult
            Assert.NotNull(okResult.Value); // Ensure response value is not null
        }

        [Fact]
        public async Task GetProductById_ReturnsOkAndNotNull()
        {
            // Arrange
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(1))
                .ReturnsAsync(new Product { Id = 1,Name = "Joe" ,Description = "I LOVE INF", Price = 354}); // Returns an empty product instead of null

            var controller = new ProductsController(mockRepo.Object);

            // Act
            var result = await controller.GetProduct(1);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Product>>(result); // Ensure correct return type
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result); // Ensure response is OK
            Assert.NotNull(okResult.Value); // Ensure response contains a value
        }
    }
}

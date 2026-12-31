using eCommerce.SharedLibrary.Responses;
using FakeItEasy;
using FluentAssertions;
using FluentAssertions.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Presentation.Controllers;

namespace UnitTest.ProductApi.Controllers
{
    public class ProductControllerTest
    {
        private readonly IProduct productInterface;
        private readonly ProductsController productsController;
        public ProductControllerTest()
        {
            // Set up dependencies
            productInterface = A.Fake<IProduct>();

            // Set up System Under test - SUT
            productsController = new ProductsController(productInterface);
        }

        // GET ALL PRODUCTS
        [Fact]
        public async Task GetProduct_WhenProductExists_ReturnOkResponseWithProducts()
        {
            // Arrange
            var products = new List<Product>()
            {
                new(){ Id = 1, Name = "Product 1", Quantity = 10, Price = 100.70m, },
                new(){ Id = 2, Name = "Product 2", Quantity = 110, Price = 1004.70m, },
            };

            // Set up fake response for GetAllAsync method
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);

            // Act
            var result = await productsController.GetProducts();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var returnedProducts = okResult.Value as IEnumerable<ProductDTO>;
            returnedProducts.Should().NotBeNull();
            returnedProducts.Should().HaveCount(2);
            returnedProducts.First().Id.Should().Be(1);
            returnedProducts.Last().Id.Should().Be(2);
        }

        [Fact]
        public async Task GetProducts_WhenNoProductExists_ReturnNotFoundResponse()
        {
            // Arrange
            var products = new List<Product>();

            // Set up fake response for GetAllAsync();
            A.CallTo<Task<IEnumerable<Product>>>(() => productInterface.GetAllAsync()).Returns(products);

            // Act
            var result = await productsController.GetProducts();

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            var message = notFoundResult.Value as string;
            message.Should().Be("No products detected in the database");
        }

        // CREATE PRODUCT
        [Fact]
        public async Task CreateProduct_WhenModelStateIsInvalid_ReturnBadRequest()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 34, 67.95m);
            productsController.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await productsController.CreateProduct(productDTO);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task CreateProduct_WhenCreateIsSuccesful_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 34, 67.95m);
            var response = new Response(true, "Created");

            // Act
            A.CallTo<Task<Response>>(() => productInterface.CreateAsync(A<Product>.Ignored)).Returns(response);
            var result = await productsController.CreateProduct(productDTO);

            // Assert
            var OkResult = result.Result as OkObjectResult;
            OkResult.Should().NotBeNull();
            OkResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = OkResult.Value as Response;
            responseResult!.Flag.Should().BeTrue();
            responseResult!.Message.Should().Be("Created");
        }

        [Fact]
        public async Task CreateProduct_WhenCreateFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 78, 45.36m);
            var response = new Response(false, "Failed");

            // Act
            A.CallTo(() => productInterface.CreateAsync(A<Product>.Ignored)).Returns(response);
            var result = await productsController.CreateProduct(productDTO);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult.Should().NotBeNull();
            responseResult!.Flag.Should().BeFalse();
            responseResult!.Message.Should().Be("Failed");
        }

        [Fact]
        public async Task UpdateProduct_WhenUpdateIsSuccessful_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 78, 45.36m);
            var response = new Response(true, "Updated");

            // Act
            A.CallTo((() => productInterface.UpdateAsync(A<Product>.Ignored))).Returns(response);
            var result = await productsController.UpdateProduct(productDTO);

            // Assert
            var OkResult = result.Result as OkObjectResult;
            OkResult.Should().NotBeNull();
            OkResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = OkResult.Value as Response;
            responseResult!.Flag.Should().BeTrue();
            responseResult!.Message.Should().Be("Updated");
        }

        [Fact]
        public async Task UpdateProduct_WhenUpdateFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 78, 45.36m);
            var response = new Response(false, "Update Failed");

            // Act
            A.CallTo((() => productInterface.UpdateAsync(A<Product>.Ignored))).Returns(response);
            var result = await productsController.UpdateProduct(productDTO);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult!.Flag.Should().BeFalse();
            responseResult!.Message.Should().Be("Update Failed");
        }

        [Fact]
        public async Task DeleteProduct_WhenDeleteIsSuccessful_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 78, 45.36m);
            var response = new Response(true, "Deleted successfully");

            // Act
            // Set up to get fake response from DeleteAsync()
            A.CallTo((() => productInterface.DeleteAsync(A<Product>.Ignored))).Returns(response);
            var result = await productsController.DeleteProduct(productDTO);

            // Assert
            var OkResult = result.Result as OkObjectResult;
            OkResult.Should().NotBeNull();
            OkResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = OkResult.Value as Response;
            responseResult!.Flag.Should().BeTrue();
            responseResult!.Message.Should().Be("Deleted successfully");
        }

        [Fact]
        public async Task DeleteProduct_WhenDeleteFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 78, 45.36m);
            var response = new Response(false, "Delete Failed");

            // Act
            // Set up to get fake response from DeleteAsync()
            A.CallTo((() => productInterface.DeleteAsync(A<Product>.Ignored))).Returns(response);
            var result = await productsController.DeleteProduct(productDTO);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult!.Flag.Should().BeFalse();
            responseResult!.Message.Should().Be("Delete Failed");
        }
    }
}

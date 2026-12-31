using FakeItEasy;
using FluentAssertions;
using OrderApi.Application.DTOs;
using OrderApi.Application.Interfaces;
using OrderApi.Application.Services;
using OrderApi.Domain.Entities;
using System.Linq.Expressions;
using System.Net;

namespace UnitTest.OrderApi.Services
{
    public class OrderServiceTest
    {
        private readonly IOrderService _orderServiceInterface;
        private readonly IOrder _orderInterface;
        public OrderServiceTest()
        {
            _orderInterface = A.Fake<IOrder>();
            _orderServiceInterface = A.Fake<IOrderService>();
        }

        // CREATE FAKE HTTP MESSAGE HANDLER
        public class FakeHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
        {
            private readonly HttpResponseMessage _response = response;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(_response);
            }
        }

        // CREATE FAKE HTTP CLIENT USING FAKE HTTP MESSAGE HANDLER
        private static HttpClient CreateFakeHTTPClient(object o)
        {
            var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(o)
            };
            var fakeHttpMessageHandler = new FakeHttpMessageHandler(httpResponseMessage);
            var httpClient = new HttpClient(fakeHttpMessageHandler)
            {
                BaseAddress = new Uri("http://localhost")
            };

            return httpClient;
        }


        // GET PRODUCT 
        [Fact]
        public async Task GetProduct_ValidProductId_ReturnProduct()
        {
            // Arrange
            var productId = 1;
            var productDTO = new ProductDTO(1, "Product 1", 13, 56.78m);
            var httpClient = CreateFakeHTTPClient(productDTO);

            // System Under Test - SUT
            // We only the httpClient to make calls
            // Specify only httpClinet and null to the rest
            var orderService = new OrderService(null!, httpClient, null!);

            // Act
            var result = await orderService.GetProduct(productId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(productId);
            result.Name.Should().Be("Product 1");
        }

        [Fact]
        public async Task GetProduct_InvalidProductId_ReturnNull()
        {
            // Arrange
            var productId = 1;
            var productDTO = new ProductDTO(1, "Product 1", 13, 56.78m);
            var httpClient = CreateFakeHTTPClient(null!);

            // System Under Test - SUT
            // We only the httpClient to make calls
            // Specify only httpClinet and null to the rest
            var orderService = new OrderService(null!, httpClient, null!);

            // Act
            var result = await orderService.GetProduct(productId);

            // Assert
            result.Should().BeNull();
        }

        // GET CLIENT ORDERS BY ID
        [Fact]
        public async Task GetOrdersByClientId_OrdersExist_ReturnOrderDetails()
        {
            // Arrange
            var clientId = 1;
            var orders = new List<Order>()
            {
                new(){ Id = 1, ProductId = 1, ClientId = clientId, PurchaseQuantity = 1, OrderedDate = DateTime.UtcNow },
                new(){ Id = 2, ProductId = 2, ClientId = clientId, PurchaseQuantity = 2, OrderedDate = DateTime.UtcNow },
            };

            // Mock the GetOrdersBy method
            A.CallTo(() => _orderInterface.GetOrdersAsync(A<Expression<Func<Order, bool>>>.Ignored)).Returns(orders);
            var orderService = new OrderService(_orderInterface, null!, null!);

            // Act
            var result = await orderService.GetOrdersByClientId(clientId);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(orders.Count);
            result.Should().HaveCountGreaterThanOrEqualTo(2);
        }
    }
}

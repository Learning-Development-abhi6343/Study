using eCommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interfaces;
using OrderApi.Application.Services;

namespace OrderApi.Presentation.Controllers
{
    /// <summary>
    /// Handles HTTP requests related to orders.
    /// </summary>
    /// <param name="orderInterface">The interface for accessing order data.</param>
    /// <param name="orderService">The service for processing order operations.</param>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController(IOrder orderInterface, IOrderService orderService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all orders and converts them to order DTOs.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The result contains the order DTOs or a 404 Not Found response if no orders or converted DTOs are available.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders()
        {
            var orders = await orderInterface.GetAllAsync();
            if (!orders.Any())
                return NotFound("No order detected in the database");

            var (_, list) = OrderConversion.FromEntity(null, orders);
            return !list!.Any() ? NotFound() : Ok(list);
        }

        /// <summary>
        /// Retrieves an order by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the order to retrieve.</param>
        /// <returns>A task that resolves to an HTTP 200 response containing the order DTO, or an HTTP 404 response if the order is not found.</returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDTO>> GetOrder(int id)
        {
            var order = await orderInterface.FindByIdAsync(id);
            if (order is null)
                return NotFound(null);
            var (_order, _) = OrderConversion.FromEntity(order, null);
            return Ok(_order);
        }

        /// <summary>
        /// Retrieves orders for the specified client.
        /// </summary>
        /// <param name="clientId">The positive identifier of the client.</param>
        /// <returns>A task that resolves to an HTTP 200 response containing the orders, HTTP 400 if the client identifier is invalid, or HTTP 404 if no orders are found.</returns>
        [HttpGet("client/{clientId:int}")]
        public async Task<ActionResult<OrderDTO>> GetClientOrders(int clientId)
        {
            if (clientId <= 0)
                return BadRequest("Invalid data provided");
            var orders = await orderService.GetOrdersByClientId(clientId);
            return !orders.Any() ? NotFound(null) : Ok(orders);
        }

        /// <summary>
        /// Retrieves the details of the specified order.
        /// </summary>
        /// <param name="orderId">The positive identifier of the order.</param>
        /// <returns>A task that resolves to an HTTP 200 response with the order details, HTTP 400 if the identifier is invalid, or HTTP 404 if the order is not found.</returns>
        [HttpGet("details/{orderId:int}")]
        public async Task<ActionResult<OrderDetailsDTO>> GetOrderDetails(int orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid data provided");
            var orderDetail = await orderService.GetOrderDetails(orderId);
            return orderDetail.OrderId > 0 ? Ok(orderDetail) : NotFound("No order found");
        }

        /// <summary>
        /// Validates and creates a new order asynchronously.
        /// </summary>
        /// <param name="orderDTO">The order details to create.</param>
        /// <returns>A task that returns an OK response if the order is created successfully, or a Bad Request response if validation or creation fails.</returns>
        [HttpPost]
        public async Task<ActionResult<Response>> CreateOrder(OrderDTO orderDTO)
        {
            // Check model state if all data annotations are passed.
            if (!ModelState.IsValid)
                return BadRequest("Incomplete data submitted");

            // Convert to entity
            var getEntity = OrderConversion.ToEntity(orderDTO);
            // The database generates the identity for new orders.
            // getEntity.Id = 0;
            var response = await orderInterface.CreateAsync(getEntity);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        /// <summary>
        /// Updates an existing order using the provided order details.
        /// </summary>
        /// <param name="orderDTO">The order details to update.</param>
        /// <returns>A task containing an HTTP 200 response if the update succeeds or an HTTP 400 response if it fails.</returns>
        [HttpPut]
        public async Task<ActionResult<Response>> UpdateOrder(OrderDTO orderDTO)
        {
            // Convert from dto to entity
            var order = OrderConversion.ToEntity(orderDTO);
            var response = await orderInterface.UpdateAsync(order);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        /// <summary>
        /// Asynchronously deletes the specified order.
        /// </summary>
        /// <param name="orderDTO">The data transfer object representing the order to delete.</param>
        /// <returns>A task that resolves to an HTTP 200 response if deletion succeeds or an HTTP 400 response if it fails.</returns>
        [HttpDelete]
        public async Task<ActionResult<Response>> DeleteOrder(OrderDTO orderDTO)
        {
            // Convert from DTo to entity
            var order = OrderConversion.ToEntity(orderDTO);
            var response = await orderInterface.DeleteAsync(order);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

    }
}

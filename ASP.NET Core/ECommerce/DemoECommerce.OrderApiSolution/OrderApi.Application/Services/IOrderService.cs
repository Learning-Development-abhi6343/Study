using OrderApi.Application.DTOs;

namespace OrderApi.Application.Services
{
    /// <summary>
    /// Defines a contract for managing orders.
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Asynchronously retrieves the orders associated with the specified client.
        /// </summary>
        /// <param name="clientId">The unique identifier of the client.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of <see cref="OrderDTO" /> objects associated with the client.</returns>
        Task<IEnumerable<OrderDTO>> GetOrdersByClientId(int clientId);

        /// <summary>
        /// Retrieves the details of the specified order asynchronously.
        /// </summary>
        /// <param name="orderId">The identifier of the order to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the order details.</returns>
        Task<OrderDetailsDTO> GetOrderDetails(int orderId);
    }
}

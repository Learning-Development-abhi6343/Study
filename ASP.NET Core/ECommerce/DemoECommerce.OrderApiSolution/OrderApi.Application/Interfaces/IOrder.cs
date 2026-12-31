using eCommerce.SharedLibrary.Interface;
using OrderApi.Domain.Entities;
using System.Linq.Expressions;

namespace OrderApi.Application.Interfaces
{
    /// <summary>
    /// Defines a contract for operations on <see cref="Order" /> entities.
    /// </summary>
    public interface IOrder : IGenericInterface<Order>
    {
        /// <summary>
        /// Asynchronously retrieves orders that match the specified predicate.
        /// </summary>
        /// <param name="predicate">An expression that determines which orders to retrieve.</param>
        /// <returns>A task whose result is a collection of matching orders.</returns>
        Task<IEnumerable<Order>> GetOrdersAsync(Expression<Func<Order, bool>> predicate);
    }
}

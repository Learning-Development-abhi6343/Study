using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using OrderApi.Application.Interfaces;
using OrderApi.Domain.Entities;
using OrderApi.Infrastructure.Data;
using System.Linq.Expressions;

namespace OrderApi.Infrastructure.Repositories
{
    /// <summary>
    /// Provides data access for orders.
    /// </summary>
    /// <param name="db">The database context used to manage orders.</param>
    public class OrderRepository(OrderDbContext db) : IOrder
    {
        /// <summary>
        /// Asynchronously creates and saves an order.
        /// </summary>
        /// <param name="entity">The order to create.</param>
        /// <returns>A task whose result is a response indicating whether the order was placed successfully.</returns>
        public async Task<Response> CreateAsync(Order entity)
        {
            try
            {
                var order = db.Orders.Add(entity).Entity;
                await db.SaveChangesAsync();
                return order.Id > 0 ? new Response(true, "Order placed successfully") : new Response(false, "Error occurred while placing order");
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                return new Response(false, "Error occurred while placing order");
            }
        }

        /// <summary>
        /// Asynchronously deletes the specified order from the database.
        /// </summary>
        /// <param name="entity">The order to delete.</param>
        /// <returns>A task whose result indicates whether the order was deleted successfully, was not found, or could not be deleted due to an error.</returns>
        public async Task<Response> DeleteAsync(Order entity)
        {
            try
            {
                var order = await FindByIdAsync(entity.Id);
                if (order is null)
                    return new Response(false, "Order not found");

                db.Orders.Remove(entity);
                await db.SaveChangesAsync();
                return new Response(true, "Order deleted successfully");
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                return new Response(false, "Error occurred while deleting order");
            }
        }

        /// <summary>
        /// Asynchronously retrieves an order by its identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<Order> FindByIdAsync(int id)
        {
            try
            {
                var order = await db.Orders.FindAsync(id);
                return order is not null ? order : null!;
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                throw new Exception("Error occurred while retreiving order");
            }
        }

        /// <summary>
        /// Asynchronously retrieves all orders without change tracking.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try
            {
                var orders = await db.Orders.AsNoTracking().ToListAsync();
                return orders is not null ? orders : null!;
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                throw new Exception("Error occurred while retreiving orders");
            }
        }

        /// <summary>
        /// Asynchronously retrieves the first order that matches the specified predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<Order> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var order = await db.Orders.Where(predicate).FirstOrDefaultAsync();
                return order is not null ? order : null!;
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                throw new Exception("Error occurred while retreiving order");
            }
        }

        /// <summary>
        /// Asynchronously retrieves orders that match the specified predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<IEnumerable<Order>> GetOrdersAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var orders = await db.Orders.Where(predicate).ToListAsync();
                return orders is not null ? orders : null!;
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                throw new Exception("Error occurred while retreiving orders");
            }
        }

        /// <summary>
        /// Asynchronously updates an existing order.
        /// </summary>
        /// <param name="entity">The order containing the updated information.</param>
        /// <returns>A task whose result indicates whether the update succeeded and provides a corresponding message.</returns>
        public async Task<Response> UpdateAsync(Order entity)
        {
            try
            {
                var order = await FindByIdAsync(entity.Id);
                if (order is null)
                    return new Response(false, $"Order not found");
                db.Entry(order).State = EntityState.Detached;
                db.Orders.Update(entity);
                await db.SaveChangesAsync();
                return new Response(true, "Order updated successfully");
            }
            catch (Exception ex)
            {
                // Log Original Exception
                LogException.LogExceptions(ex);

                // Display scary-free message to client
                return new Response(false, "Error occurred while updating order");
            }
        }
    }
}

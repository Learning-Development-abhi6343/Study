using eCommerce.SharedLibrary.Responses;
using System.Linq.Expressions;
namespace eCommerce.SharedLibrary.Interface
{
    /// <summary>
    /// Defines a generic interface for reference types.
    /// </summary>
    /// <typeparam name="T">The reference type used by the interface.</typeparam>
    public interface IGenericInterface<T> where T : class
    {
        /// <summary>
        /// Asynchronously creates the specified entity.
        /// </summary>
        /// <param name="entity">The entity to create.</param>
        /// <returns>A task that represents the asynchronous operation and contains the creation response.</returns>
        Task<Response> CreateAsync(T entity);

        /// <summary>
        /// Asynchronously updates the specified entity.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>A task that represents the asynchronous operation and contains the update response.</returns>
        Task<Response> UpdateAsync(T entity);

        /// <summary>
        /// Asynchronously deletes the specified entity.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        /// <returns>A task that represents the asynchronous operation and contains the deletion response.</returns>
        Task<Response> DeleteAsync(T entity);

        /// <summary>
        /// Asynchronously retrieves all items.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains all items of type <typeparamref name="T" />.</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Asynchronously finds an entity by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to find.</param>
        /// <returns>A task that represents the asynchronous operation and contains the matching entity.</returns>
        Task<T> FindByIdAsync(int id);

        /// <summary>
        /// Asynchronously retrieves an entity that matches the specified predicate.
        /// </summary>
        /// <param name="predicate">The expression that defines the criteria for selecting the entity.</param>
        /// <returns>A task that represents the asynchronous operation and contains the matching entity.</returns>
        Task<T> GetByAsync(Expression<Func<T, bool>> predicate);
    }
}

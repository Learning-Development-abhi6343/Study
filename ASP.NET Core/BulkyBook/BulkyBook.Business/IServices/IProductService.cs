using BulkyBook.Models;

namespace BulkyBook.Business.IServices
{
    public interface IProductService
    {
        Task<Product?> GetProductByIdAsync(int id, bool includecategory = false);

        Task<IEnumerable<Product>> GetAllProductsAsync(bool includecategory = false);

        Task<Product> CreateProductAsync(Product Product);

        Task UpdateProductAsync(Product Product);

        Task DeleteProductAsync(int id);
    }
}

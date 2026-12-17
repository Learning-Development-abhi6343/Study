using BulkyBook.Business.IServices;
using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;
        public ProductService(ApplicationDbContext db)
        {
            this._db = db;
        }
        public async Task<Product> CreateProductAsync(Product Product)
        {
            this._db.Products.Add(Product);
            await this._db.SaveChangesAsync();
            return Product;
        }

        public async Task DeleteProductAsync(int id)
        {
            var Product = await this._db.Products.FirstOrDefaultAsync(c => c.Id == id) ?? throw new KeyNotFoundException($"Product with Id {id} not found.");
            this._db.Products.Remove(Product);
            await this._db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync(bool includecategory = false)
        {
            var query = this._db.Products.AsQueryable();
            if (includecategory)
            {
                query = query.Include(p => p.Category);
            }
            return await query.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id, bool includecategory = false)
        {
            var query = this._db.Products.AsQueryable();
            if (includecategory)
            {
                query = query.Include(p => p.Category);
            }
            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateProductAsync(Product Product)
        {
            this._db.Products.Update(Product);
            await this._db.SaveChangesAsync();
        }

        //public async Task<bool> UpdateProductAsync(Product Product)
        //{
        //    var existingProduct = await _db.Products
        //        .FirstOrDefaultAsync(c => c.Id == Product.Id);

        //    if (existingProduct is null)
        //    {
        //        return false;
        //    }

        //    // Copy only fields the form is allowed to edit.
        //    existingProduct.Name = Product.Name;
        //    existingProduct.DisplayOrder = Product.DisplayOrder;

        //    await _db.SaveChangesAsync();
        //    return true;
        //}
    }
}

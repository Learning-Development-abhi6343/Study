using BulkyBook.Business.IServices;
using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _db;
        public CategoryService(ApplicationDbContext db)
        {
            this._db = db;
        }
        public async Task<Category> CreateCategoryAsync(Category category)
        {
            this._db.Categories.Add(category);
            await this._db.SaveChangesAsync();
            return category;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await this._db.Categories.FirstOrDefaultAsync(c => c.Id == id) ?? throw new KeyNotFoundException($"Category with Id {id} not found.");
            this._db.Categories.Remove(category);
            await this._db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await this._db.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await this._db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> IsCategoryNameUniqueAsync(string name, int? categoryId = null)
        {
            /*if (categoryId.HasValue)
            {
                 return !await this._db.Categories.AsNoTracking().AsAsyncEnumerable().AnyAsync(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase) && c.Id != categoryId.Value);
            }
            return !await this._db.Categories.AsNoTracking().AsAsyncEnumerable().AnyAsync(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));*/
            return !await this._db.Categories.AnyAsync(c => c.Name == name && (!categoryId.HasValue || c.Id != categoryId.Value));
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            this._db.Categories.Update(category);
            await this._db.SaveChangesAsync();
        }

        //public async Task<bool> UpdateCategoryAsync(Category category)
        //{
        //    var existingCategory = await _db.Categories
        //        .FirstOrDefaultAsync(c => c.Id == category.Id);

        //    if (existingCategory is null)
        //    {
        //        return false;
        //    }

        //    // Copy only fields the form is allowed to edit.
        //    existingCategory.Name = category.Name;
        //    existingCategory.DisplayOrder = category.DisplayOrder;

        //    await _db.SaveChangesAsync();
        //    return true;
        //}
    }
}

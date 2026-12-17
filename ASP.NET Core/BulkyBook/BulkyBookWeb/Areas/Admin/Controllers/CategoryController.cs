using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            this._categoryService = categoryService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var categories = await this._categoryService.GetAllCategoriesAsync();
            return this.View(categories);
        }

        public IActionResult Create()
        {
            return this.View();
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreatePOST(Category category)
        {
            if (this.ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(category.Name) && !await this._categoryService.IsCategoryNameUniqueAsync(category.Name))
                {
                    this.ModelState.AddModelError("Name", "Category name already exists.");
                    return this.View(category);
                }

                await this._categoryService.CreateCategoryAsync(category);
                this.TempData["success"] = "Category created successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }

            return this.View(category);
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id == 0)
            {
                return this.NotFound();
            }

            var category = await this._categoryService.GetCategoryByIdAsync(id.Value);
            if (category == null)
            {
                return this.NotFound();
            }

            return this.View(category);
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        [ActionName("Update")]
        public async Task<IActionResult> UpdatePOST(Category category)
        {
            if (this.ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(category.Name) && !await this._categoryService.IsCategoryNameUniqueAsync(category.Name, category.Id))
                {
                    this.ModelState.AddModelError("Name", "Category name already exists.");
                    return this.View(category);
                }

                //var updated = await _categoryService.UpdateCategoryAsync(category);
                //if (!updated)
                //{
                //    return NotFound();
                //}

                await this._categoryService.UpdateCategoryAsync(category);
                this.TempData["success"] = "Category updated successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }

            return this.View(category);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id == 0)
            {
                return this.NotFound();
            }

            var category = await this._categoryService.GetCategoryByIdAsync(id.Value);
            if (category is null)
            {
                return this.NotFound();
            }

            return this.View(category);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePOST(int id)
        {
            var category = await this._categoryService.GetCategoryByIdAsync(id);
            if (category is null)
            {
                return this.NotFound();
            }

            await this._categoryService.DeleteCategoryAsync(id);
            this.TempData["success"] = "Category deleted successfully.";
            return this.RedirectToAction(nameof(this.Index));
        }
    }
}

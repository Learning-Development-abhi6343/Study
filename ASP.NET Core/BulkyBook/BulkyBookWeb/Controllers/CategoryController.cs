using BulkyBookWeb.Data;
using BulkyBookWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoryController(ApplicationDbContext db)
        {
            this._db = db;
        }

        public IActionResult Index()
        {
            var categories = this._db.Categories.ToList();
            return this.View(categories);
        }

        public IActionResult Create()
        {
            return this.View();
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public IActionResult CreatePOST(Category category)
        {
            if (this.ModelState.IsValid)
            {
                if (this._db.Categories.Any(c => c.Name.ToLower() == category.Name.ToLower()))
                {
                    this.ModelState.AddModelError("Name", "Category name already exists.");
                    return this.View(category);
                }

                this._db.Categories.Add(category);
                this._db.SaveChanges();
                this.TempData["success"] = "Category created successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }

            return this.View(category);
        }

        public IActionResult Update(int? id)
        {
            if (id == null || id == 0)
            {
                return this.NotFound();
            }

            var category = this._db.Categories.Find(id);
            if (category == null)
            {
                return this.NotFound();
            }

            return this.View(category);
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        [ActionName("Update")]
        public IActionResult UpdatePOST(Category category)
        {
            if (this.ModelState.IsValid)
            {
                if (this._db.Categories.Any(c => c.Name.ToLower() == category.Name.ToLower() && c.Id != category.Id))
                {
                    this.ModelState.AddModelError("Name", "Category name already exists.");
                    return this.View(category);
                }

                this._db.Categories.Update(category);
                this._db.SaveChanges();
                this.TempData["success"] = "Category updated successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }

            return this.View(category);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return this.NotFound();
            }

            var category = this._db.Categories.Find(id);
            if (category == null)
            {
                return this.NotFound();
            }

            return this.View(category);
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            var category = this._db.Categories.Find(id);
            if(category == null)
            {
                return this.NotFound();
            }

            this._db.Categories.Remove(category);
            this._db.SaveChanges();
            this.TempData["success"] = "Category deleted successfully.";
            return this.RedirectToAction(nameof(this.Index));
        }
    }
}

using BulkyBook.Business.IServices;
using BulkyBook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;

namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            this._productService = productService;
            this._categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            //var products = await this._productService.GetAllProductsAsync();
            //return this.View(products);

            return this.View();
        }

        public async Task<IActionResult> Upsert()
        {
            IEnumerable<SelectListItem> categoryList = (await this._categoryService.GetAllCategoriesAsync()).Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString(CultureInfo.InvariantCulture),
            });

            // this.ViewData["categories"] = categoryList;
            this.ViewBag.categories = categoryList;
            return this.View();
        }

        [HttpPost]
        [ActionName("Upsert")]
        public async Task<IActionResult> UpsertPOST(Product Product)
        {
            if (this.ModelState.IsValid)
            {
                await this._productService.CreateProductAsync(Product);
                this.TempData["success"] = "Product created successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }

            return this.View(Product);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id == 0)
            {
                return this.NotFound();
            }

            var Product = await this._productService.GetProductByIdAsync(id.Value);
            if (Product is null)
            {
                return this.NotFound();
            }

            return this.View(Product);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePOST(int id)
        {
            var Product = await this._productService.GetProductByIdAsync(id);
            if (Product is null)
            {
                return this.NotFound();
            }

            await this._productService.DeleteProductAsync(id);
            this.TempData["success"] = "Product deleted successfully.";
            return this.RedirectToAction(nameof(this.Index));
        }


        #region API CALLS

        public async Task<IActionResult> GetAll()
        {
            var products = await this._productService.GetAllProductsAsync(includecategory: true);
            return this.Json(new { data = products });
        }
        #endregion
    }
}

using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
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
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IProductService productService, ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            this._productService = productService;
            this._categoryService = categoryService;
            this._webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            //var products = await this._productService.GetAllProductsAsync();
            //return this.View(products);

            return this.View();
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            var categories = await this._categoryService.GetAllCategoriesAsync();

            var productVM = new ProductVM()
            {
                CategoryList = categories.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString(CultureInfo.InvariantCulture),
                }),
                Product = new(),
            };

            if (id is null || id == 0)
            {
                // Create product
                return this.View(productVM);
            }
            else
            {
                productVM.Product = (await this._productService.GetProductByIdAsync(id.Value))!;
                return this.View(productVM);
            }
        }

        [HttpPost]
        [ActionName("Upsert")]
        public async Task<IActionResult> UpsertPOST(ProductVM productVM, IFormFile? file)
        {
            if (this.ModelState.IsValid)
            {
                var wwwRootPath = this._webHostEnvironment.WebRootPath;

                if (file is not null)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var productPath = Path.Combine("images", "products");
                    var finalPath = Path.Combine(wwwRootPath, productPath);

                    if (!Directory.Exists(finalPath))
                    {
                        Directory.CreateDirectory(finalPath);
                    }

                    // Save the new image
                    await using var fileStream = new FileStream(Path.Combine(finalPath, fileName), FileMode.Create);
                    await file.CopyToAsync(fileStream);

                    productVM.Product.ImageUrl = Path.Combine(@"\", productPath, fileName).Replace("\\", "/");
                }

                if (productVM.Product.Id == 0)
                {
                    await this._productService.CreateProductAsync(productVM.Product);
                }
                else
                {
                    await this._productService.UpdateProductAsync(productVM.Product);
                }

                this.TempData["success"] = "Product created successfully.";
                return this.RedirectToAction(nameof(this.Index));
            }
            else
            {
                var categories = await this._categoryService.GetAllCategoriesAsync();

                productVM = new ProductVM()
                {
                    CategoryList = categories.Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString(CultureInfo.InvariantCulture),
                    }),
                };

                return this.View();
            }
        }

        #region API CALLS

        public async Task<IActionResult> GetAll()
        {
            var products = await this._productService.GetAllProductsAsync(includecategory: true);
            return this.Json(new { data = products });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id == 0)
            {
                return this.Json(new { success = false, message = "Invalid product ID." });
            }

            var productToBeDeleted = await this._productService.GetProductByIdAsync(id.Value);
            if (productToBeDeleted is null)
            {
                return this.Json(new { success = false, message = "Product not found." });
            }

            // Delete product image if that exists
            if (!string.IsNullOrEmpty(productToBeDeleted.ImageUrl))
            {
                var imagePath = Path.Combine(this._webHostEnvironment.WebRootPath, productToBeDeleted.ImageUrl.TrimStart('\\', '/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }
            await this._productService.DeleteProductAsync(id.Value);
            return Json(new { success = true, message = "Product deleted successfully." });
        }
        #endregion
    }
}

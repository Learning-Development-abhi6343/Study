using BulkyBook.Business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        public HomeController(IProductService productService)
        {
            this._productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await this._productService.GetAllProductsAsync(includecategory: true);
            return this.View(products);
        }

        public async Task<IActionResult> Details(int productId)
        {
            var product = await this._productService.GetProductByIdAsync(productId, includecategory: true);
            return this.View(product);
        }

        public IActionResult Privacy()
        {
            return this.View();
        }
    }
}

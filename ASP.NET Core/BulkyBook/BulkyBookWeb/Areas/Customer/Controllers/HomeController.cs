using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IShoppingCartService _shoppingCartService;
        public HomeController(IProductService productService, IShoppingCartService shoppingCartService)
        {
            this._productService = productService;
            this._shoppingCartService = shoppingCartService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await this._productService.GetAllProductsAsync(includecategory: true);
            return this.View(products);
        }

        public async Task<IActionResult> Details(int productId)
        {
            var product = await this._productService.GetProductByIdAsync(productId, includecategory: true);
            if (product is null)
            {
                return this.NotFound();
            }

            var cart = new ShoppingCart()
            {
                Product = product,
                Count = 1,
                ProductId = productId,
            };

            return this.View(cart);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Details(ShoppingCart shoppingCart)
        {
            var claimsIdentity = (ClaimsIdentity?)User.Identity;

            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            shoppingCart.ApplicationUserId = userId;

            await this._shoppingCartService.AddToCartAsync(shoppingCart);

            var count = await this._shoppingCartService.GetCartCountAsync(userId);
            HttpContext.Session.SetInt32(SD.SessionCart, count);

            TempData["success"] = "Items added to cart";
            // return this.RedirectToAction(nameof(Details), new { productId = shoppingCart.ProductId });
            return this.RedirectToAction(nameof(Index));
        }
    }
}

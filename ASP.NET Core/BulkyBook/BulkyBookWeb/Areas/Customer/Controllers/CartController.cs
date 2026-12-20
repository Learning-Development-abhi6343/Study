using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IOrderService _orderService;
        public CartController(IProductService productService, IShoppingCartService shoppingCartService, IApplicationUserService applicationUserService, IOrderService orderService)
        {
            (this._productService, this._shoppingCartService, this._applicationUserService, this._orderService) = (productService, shoppingCartService, applicationUserService, orderService);
        }

        public async Task<IActionResult> Index()
        {
            var claimsIdentity = (ClaimsIdentity?)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return this.Unauthorized();
            }

            var cartItems = await this._shoppingCartService.GetUserCartItemAsync(userId);
            var user = await this._applicationUserService.GetUserByIdAsync(userId);
            var ShoppingCartVM = new ShoppingCartVM()
            {
                ShoppingCartList = cartItems,
                OrderHeader = new()
                {
                    ApplicationUser = user!,
                    ApplicationUserId = userId,
                    Name = user!.Name,
                    PhoneNumber = user.PhoneNumber ?? string.Empty,
                    StreetAddress = user.StreetAddress ?? string.Empty,
                    City = user.City ?? string.Empty,
                    State = user.State ?? string.Empty,
                    PostalCode = user.PostalCode ?? string.Empty,
                },
            };

            foreach (var cart in ShoppingCartVM.ShoppingCartList)
            {
                ShoppingCartVM.OrderHeader.OrderTotal += cart.Price * cart.Count;
            }

            return this.View(ShoppingCartVM);
        }

        [HttpPost]
        [ActionName(nameof(Index))]
        public async Task<IActionResult> IndexPOST(ShoppingCartVM shoppingCartVM)
        {
            var claimsIdentity = (ClaimsIdentity?)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return this.Unauthorized();
            }

            var cartItems = await this._shoppingCartService.GetUserCartItemAsync(userId);


            shoppingCartVM.ShoppingCartList = cartItems;
            shoppingCartVM.OrderHeader.OrderDate = DateTime.UtcNow;
            shoppingCartVM.OrderHeader.ApplicationUserId = userId;

            foreach (var cart in shoppingCartVM.ShoppingCartList)
            {
                shoppingCartVM.OrderHeader.OrderTotal += cart.Price * cart.Count;
            }

            shoppingCartVM.OrderHeader.OrderStatus = SD.StatusApproved;
            shoppingCartVM.OrderHeader.OrderDetails = [.. shoppingCartVM.ShoppingCartList.Select(cart => new OrderDetails()
            {
                ProductId = cart.ProductId,
                Price = cart.Price,
                Count = cart.Count,
            })];

            // Create Order
            await this._orderService.CreateOrderAsync(shoppingCartVM.OrderHeader);

            return this.RedirectToAction(nameof(OrderConfirmation), new { id = shoppingCartVM.OrderHeader.Id });
        }

        public async Task<IActionResult> OrderConfirmation(int id)
        {
            return this.View(id);
        }

        public async Task<IActionResult> Plus(int cartId)
        {
            var cart = await this._shoppingCartService.GetCartByIdAsync(cartId);
            if (cart is not null)
            {
                if (cart.Count == 1000)
                {
                    // Do nothing
                }
                else
                {
                    cart.Count++;
                    await this._shoppingCartService.UpdateCartAsync(cart);
                }
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Minus(int cartId)
        {
            var cart = await this._shoppingCartService.GetCartByIdAsync(cartId);
            if (cart is not null)
            {
                cart.Count--;
                await this._shoppingCartService.UpdateCartAsync(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Remove(int cartId)
        {
            var cart = await this._shoppingCartService.GetCartByIdAsync(cartId);
            if (cart is not null)
            {
                cart.Count = 0;
                await this._shoppingCartService.UpdateCartAsync(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCart(int cartId, int count)
        {
            var cart = await this._shoppingCartService.GetCartByIdAsync(cartId);
            if (cart is null)
            {
                return this.NotFound();
            }

            if (count <= 1)
            {
                cart.Count = 0;
            }
            else
            {
                if (count >= 1000)
                {
                    cart.Count = 1000;
                }
                else
                {
                    cart.Count = count;
                }
            }
            await this._shoppingCartService.UpdateCartAsync(cart);

            return this.Ok(new { sucess = true });
        }
    }
}

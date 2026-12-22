using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using System.Globalization;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IOrderService _orderService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        public CartController(IShoppingCartService shoppingCartService, IApplicationUserService applicationUserService, IOrderService orderService, IEmailService emailService, IConfiguration configuration)
        {
            (this._shoppingCartService, this._applicationUserService, this._orderService, this._emailService, this._configuration) = (shoppingCartService, applicationUserService, orderService, emailService, configuration);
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

            shoppingCartVM.OrderHeader.OrderStatus = SD.StatusPending;
            shoppingCartVM.OrderHeader.OrderDetails = [.. shoppingCartVM.ShoppingCartList.Select(cart => new OrderDetails()
            {
                ProductId = cart.ProductId,
                Price = cart.Price,
                Count = cart.Count,
            })];

            // Create Order
            await this._orderService.CreateOrderAsync(shoppingCartVM.OrderHeader);

            try
            {
                var domain = Request.Scheme + "://" + Request.Host.Value + "/";
                var options = new SessionCreateOptions
                {
                    SuccessUrl = domain + $"Customer/cart/OrderConfirmation?id={shoppingCartVM.OrderHeader.Id}",
                    CancelUrl = domain + "Customer/cart/Index",
                    LineItems = [],
                    Mode = "payment",
                    Metadata = new Dictionary<string, string>()
                    {
                        { "OrderId", shoppingCartVM.OrderHeader.Id.ToString(CultureInfo.CurrentCulture) },
                    }
                };

                foreach (var item in shoppingCartVM.ShoppingCartList)
                {
                    var sessionLineItem = new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(item.Price * 100),
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.Product.Title,
                            },
                        },
                        Quantity = item.Count,
                    };
                    options.LineItems.Add(sessionLineItem);
                }

                var stripeSecretKey = this._configuration.GetSection("Stripe:SecretKey").Value;
                var client = new StripeClient(stripeSecretKey);
                var service = client.V1.Checkout.Sessions;
                var session = service.Create(options);

                await this._orderService.UpdateStripePaymentAsync(shoppingCartVM.OrderHeader.Id, session.Id, session.PaymentIntentId);
                this.Response.Headers.Append("Location", session.Url);
                return new StatusCodeResult(303);
            }
            catch
            {
                this.TempData["error"] = "Payment processing failed. Please try again.";
                return this.RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var orderHeader = await this._orderService.GetOrderByIdAsync(id, includeUser: true);

            if (orderHeader is null)
            {
                return this.NotFound();
            }

            var claimsIdentity = (ClaimsIdentity?)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return this.Unauthorized();
            }
            if (orderHeader.ApplicationUserId != userId)
            {
                return RedirectToAction("AccessDenied", "Account", new { area = "Identity" });
            }

            try
            {
                var stripeSecretKey = this._configuration.GetSection("Stripe:SecretKey").Value;
                var client = new StripeClient(stripeSecretKey);
                var service = client.V1.Checkout.Sessions;
                var session = service.Get(orderHeader.SessionId);
                if (session.PaymentStatus.Equals("paid", StringComparison.OrdinalIgnoreCase))
                {
                    await this._orderService.UpdateStripePaymentAsync(id, session.Id, session.PaymentIntentId);
                    await this._orderService.UpdateOrderStatusAsync(id, SD.StatusApproved);
                    this.TempData["success"] = "Payment completed successfully! Your order has been confirmed.";
                }
                else
                {
                    this.TempData["warning"] = "Payment status is pending. Please contact support if you completed the payment.";
                }
            }
            catch
            {
                this.TempData["error"] = "Unable to verify payment status. Please contact support with your order number.";
            }

            var user = await this._applicationUserService.GetUserByIdAsync(userId);
            await this._emailService.SendOrderConfirmationEmailAsync(user!.Email!, orderHeader.Id, (decimal)orderHeader.OrderTotal);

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
                    await this.UpdateCartSessionAsync();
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
                await this.UpdateCartSessionAsync();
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
                await this.UpdateCartSessionAsync();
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
            await this.UpdateCartSessionAsync();

            return this.Ok(new { sucess = true });
        }

        private async Task UpdateCartSessionAsync()
        {
            var claimsIdentity = (ClaimsIdentity?)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is not null)
            {
                var count = await this._shoppingCartService.GetCartCountAsync(userId);
                this.HttpContext.Session.SetInt32(SD.SessionCart, count);
            }
        }
    }
}

using BulkyBook.Business.IServices;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyBookWeb.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly IShoppingCartService _shoppingCartService;
        public CartCountViewComponent(IShoppingCartService shoppingCartService)
        {
            this._shoppingCartService = shoppingCartService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User.Identity?.IsAuthenticated is false)
            {
                this.HttpContext.Session.Remove(SD.SessionCart);
                return this.View(0);
            }

            var claimsIdentity = (ClaimsIdentity?)User.Identity;
            var claim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);
            if (claim is null)
            {
                this.HttpContext.Session.Remove(SD.SessionCart);
                return this.View(0);
            }

            var sessionCount = HttpContext.Session.GetInt32(SD.SessionCart);
            if (sessionCount.HasValue)
            {
                return this.View(sessionCount.Value);
            }

            var cartCount = await this._shoppingCartService.GetCartCountAsync(claim.Value);
            this.HttpContext.Session.SetInt32(SD.SessionCart, cartCount);
            return this.View(cartCount);
        }
    }
}

using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using BulkyBookWeb.Areas.Customer.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IShoppingCartService _shoppingCartService;

        public AccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, IShoppingCartService shoppingCartService)
        {
            (this._userManager, this._roleManager, this._signInManager, this._shoppingCartService) = (userManager, roleManager, signInManager, shoppingCartService);
        }

        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM, string? returnUrl = null)
        {
            if (this.ModelState.IsValid)
            {
                var result = await this._signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password, loginVM.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    //var user = await this._userManager.FindByEmailAsync(loginVM.Email);
                    //if(user is not null)
                    //{
                    //    var count = await this._shoppingCartService.GetCartCountAsync(user.Id);
                    //    HttpContext.Session.SetInt32(SD.SessionCart, count);
                    //}

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return this.Redirect(returnUrl);
                    }
                    if (User.IsInRole(SD.RoleAdmin) || User.IsInRole(SD.RoleEmployee))
                    {
                        return this.RedirectToAction(nameof(HomeController.Index), "Dashboard", new { area = "Admin" });
                    }

                    return this.RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
                }
                else
                {
                    this.ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }
            return this.View(loginVM);
        }

        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            var model = new RegisterVM()
            {
                RoleList =
                [
                    new() { Text = SD.RoleCustomer, Value = SD.RoleCustomer },
                    new() { Text = SD.RoleAdmin, Value = SD.RoleAdmin },
                    new() { Text = SD.RoleEmployee, Value = SD.RoleEmployee },
                ]
            };
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM, string? returnUrl = null)
        {
            if (!await this._roleManager.RoleExistsAsync(SD.RoleCustomer))
            {
                await this._roleManager.CreateAsync(new IdentityRole(SD.RoleCustomer));
                await this._roleManager.CreateAsync(new IdentityRole(SD.RoleAdmin));
                await this._roleManager.CreateAsync(new IdentityRole(SD.RoleEmployee));
            }

            if (this.ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = registerVM.Email,
                    Email = registerVM.Email,
                    Name = registerVM.Name,
                    StreetAddress = registerVM.StreetAddress,
                    City = registerVM.City,
                    State = registerVM.State,
                    PostalCode = registerVM.PostalCode,
                    PhoneNumber = registerVM.PhoneNumber
                };

                var result = await this._userManager.CreateAsync(user, registerVM.Password);
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(registerVM.Role))
                    {
                        await this._userManager.AddToRoleAsync(user, registerVM.Role);
                    }
                    else
                    {
                        await this._userManager.AddToRoleAsync(user, SD.RoleCustomer);
                    }

                    await this._signInManager.SignInAsync(user, isPersistent: false);
                    // this.HttpContext.Session.SetInt32(SD.SessionCart, 0);
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return this.Redirect(returnUrl);
                    }

                    return this.RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        this.ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            return this.View(registerVM);
        }

        public IActionResult AccessDenied()
        {
            return this.View();
        }

        public async Task<IActionResult> Logout()
        {
            await this._signInManager.SignOutAsync();
            this.HttpContext.Session.SetInt32(SD.SessionCart, 0);
            return this.RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
        }
    }
}

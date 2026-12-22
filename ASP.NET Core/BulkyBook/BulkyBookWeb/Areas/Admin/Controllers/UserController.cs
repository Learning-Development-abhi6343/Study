using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
    public class UserController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UserController(IApplicationUserService applicationUserService, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            (this._applicationUserService, this._userManager, this._roleManager) = (applicationUserService, userManager, roleManager);
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ChangePassword(string userId)
        {
            var user = await this._applicationUserService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return this.NotFound();
            }

            var adminChangePasswordVM = new AdminChangePasswordVM()
            {
                UserId = userId,
                UserEmail = user.Email!,
            };

            return View(adminChangePasswordVM);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordVM adminChangePasswordVM)
        {
            if (!ModelState.IsValid)
            {
                return this.View(adminChangePasswordVM);
            }

            var user = await this._applicationUserService.GetUserByIdAsync(adminChangePasswordVM.UserId);
            if (user is null)
            {
                return this.NotFound();
            }

            var token = await this._userManager.GeneratePasswordResetTokenAsync(user);
            var identityResult = await this._userManager.ResetPasswordAsync(user, token, adminChangePasswordVM.NewPassword);
            if (identityResult.Succeeded)
            {
                TempData["success"] = $"Password for {user.Email} has been changed successfully.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in identityResult.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }

            adminChangePasswordVM.UserEmail = user.Email!;
            return this.View(adminChangePasswordVM);
        }

        [HttpPost]
        public async Task<IActionResult> RoleManagement(RoleManagementVM roleManagementVM)
        {
            var user = await this._userManager.FindByIdAsync(roleManagementVM.ApplicationUser.Id);
            if (user is null)
            {
                return this.NotFound();
            }

            var oldRole = (await this._userManager.GetRolesAsync(user)).FirstOrDefault();
            if (roleManagementVM.ApplicationUser.Role != oldRole)
            {
                // Update Role
                await this._userManager.RemoveFromRoleAsync(user, oldRole!);
                await this._userManager.AddToRoleAsync(user, roleManagementVM.ApplicationUser.Role);
            }

            TempData["success"] = "Role has been updated successfully.";
            return this.RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> RoleManagement(string userId)
        {
            var user = await this._applicationUserService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return this.NotFound();
            }

            user.Role = (await this._userManager.GetRolesAsync(user)).FirstOrDefault() ?? SD.RoleCustomer;
            var roleManagementVM = new RoleManagementVM()
            {
                ApplicationUser = user,
                RoleList = _roleManager.Roles.OrderBy(r => r.Name).Select(r => new SelectListItem() { Text = r.Name, Value = r.Name }),
                //[
                //    new() { Text = SD.RoleAdmin, Value = SD.RoleAdmin },
                //    new() { Text = SD.RoleCustomer, Value = SD.RoleCustomer },                    
                //    new() { Text = SD.RoleEmployee, Value = SD.RoleEmployee },
                //]
            };

            return this.View(roleManagementVM);
        }

        #region API CALLS
        public async Task<IActionResult> GetAll()
        {
            if (User.IsInRole(SD.RoleAdmin) || User.IsInRole(SD.RoleEmployee))
            {
                var users = await this._applicationUserService.GetAllUsersAsync();
                foreach (var user in users)
                {
                    user.Role = (await this._userManager.GetRolesAsync(user)).FirstOrDefault()!;
                }

                return this.Json(new { data = users });
            }
            return this.Unauthorized();
        }

        [HttpPost]
        public async Task<IActionResult> LockUnlock([FromBody] string userId)
        {
            var user = await this._applicationUserService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return this.NotFound(new { success = false, message = "User not found." });
            }

            if (await this._userManager.IsLockedOutAsync(user))
            {
                _ = await this._userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
                return this.Json(new { success = true, message = "User unlocked successfully" });
            }
            else
            {
                _ = await this._userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(1000));
                return this.Json(new { success = true, message = "User locked successfully" });
            }
        }
        #endregion
    }
}

using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.DataAccess.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;
        public DbInitializer(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleMagaer, ApplicationDbContext db)
        {
            (this._userManager, this._roleManager, this._db) = (userManager, roleMagaer, db);
        }
        public async Task InitializeAsync()
        {
            try
            {
                if ((await this._db.Database.GetPendingMigrationsAsync()).Any())
                {
                    await this._db.Database.MigrateAsync();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            if (!await this._roleManager.RoleExistsAsync(SD.RoleCustomer))
            {
                await this._roleManager.CreateAsync(new(SD.RoleCustomer));
                await this._roleManager.CreateAsync(new(SD.RoleAdmin));
                await this._roleManager.CreateAsync(new(SD.RoleEmployee));
            }

            var user = await this._userManager.FindByEmailAsync("admin@dotnetmastery.com");
            if (user is null)
            {
                var result = await this._userManager.CreateAsync(new()
                {
                    UserName = "admin@dotnetmastery.com",
                    Email = "admin@dotnetmastery.com",
                    EmailConfirmed = true,
                    Name = "Bhruget patel",
                    PhoneNumber = "1112223333",
                    StreetAddress = "test 123 Ave",
                    State = "IL",
                    PostalCode = "23422",
                    City = "Chicago",
                }, "Admin123*");

                if (result.Succeeded)
                {
                    user = await this._userManager.FindByEmailAsync("admin@dotnetmastery.com");
                    await this._userManager.AddToRoleAsync(user!, SD.RoleAdmin);
                }
            }
        }
    }
}

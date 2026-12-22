using BulkyBook.DataAccess.Data;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db)
        {
            this._db = db;
        }
        public async Task<IActionResult> Index()
        {
            var orders = await this._db.OrderHeaders.ToListAsync();
            var productsCount = await this._db.Products.CountAsync();
            var usersCount = await this._db.ApplicationUsers.CountAsync();

            var dashboardVM = new DashboardVM()
            {
                TotalOrders = orders.Count,
                TotalProducts = productsCount,
                TotalUsers = usersCount,
                TotalRevenue = orders.Where(o => o.OrderStatus == SD.StatusApproved || o.OrderStatus == SD.StatusShipped).Sum(o => o.OrderTotal),
            };

            return this.View(dashboardVM);
        }

        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            var orders = await this._db.OrderHeaders.ToListAsync();
            var products = await this._db.Products.Include(p => p.Category).ToListAsync();
            var categories = await this._db.Categories.ToListAsync();

            // Revenue by month (last 6 months)
            var now = DateTime.UtcNow;
            var sixMonthAgo = now.AddMonths(-5);
            var monthlyRevenue = Enumerable.Range(0, 6).Select(i =>
            {
                var month = sixMonthAgo.AddMonths(i);
                var revenue = orders.Where(o => o.OrderDate.Year == month.Year && o.OrderDate.Month == month.Month && (o.OrderStatus == SD.StatusApproved || o.OrderStatus == SD.StatusShipped)).Sum(o => o.OrderTotal);

                return new { Label = month.ToString("MMM yyyy", CultureInfo.CurrentCulture), Revenue = revenue };
            }).ToList();

            // Orders by month (last 6 months)
            var monthlyOrders = Enumerable.Range(0, 6).Select(i =>
            {
                var month = sixMonthAgo.AddMonths(i);
                var count = orders.Count(o => o.OrderDate.Year == month.Year && o.OrderDate.Month == month.Month);
                return new { Label = month.ToString("MMM yyyy", CultureInfo.CurrentCulture), Count = count };
            }).ToList();

            // Order status breakdown
            var statusBreakdown = orders.GroupBy(o => o.OrderStatus ?? "Unknown").Select(g => new { Status = g.Key, Count = g.Count() }).ToList();

            // Products per category
            var productsPerCategory = categories.ConvertAll(c => new { Category = c.Name, Count = products.Count(p => p.CategoryId == c.Id) });

            return this.Json(new { monthlyRevenue, monthlyOrders, statusBreakdown, productsPerCategory });
        }
    }
}

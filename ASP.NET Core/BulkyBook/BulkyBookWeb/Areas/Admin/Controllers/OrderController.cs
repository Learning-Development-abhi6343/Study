using BulkyBook.Business.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        [BindProperty]
        public OrderHeader OrderHeader { get; set; }
        public OrderController(IOrderService orderService, ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            (this._orderService, this._categoryService, this._webHostEnvironment) = (orderService, categoryService, webHostEnvironment);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return this.View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int orderId)
        {
            OrderHeader = (await this._orderService.GetOrderByIdAsync(orderId, includeUser: true, includeDetails: true))!;
            return this.View(OrderHeader);
        }

        [HttpPost]
        [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
        // public async Task<IActionResult> UpdateOrderDetails(OrderHeader orderHeader)
        public async Task<IActionResult> UpdateOrderDetails()
        {
            var orderHeaderFromDb = await this._orderService.GetOrderByIdAsync(OrderHeader.Id);

            if (orderHeaderFromDb is null)
            {
                return this.NotFound();
            }

            orderHeaderFromDb.Name = OrderHeader.Name;
            orderHeaderFromDb.PhoneNumber = OrderHeader.PhoneNumber;
            orderHeaderFromDb.StreetAddress = OrderHeader.StreetAddress;
            orderHeaderFromDb.City = OrderHeader.City;
            orderHeaderFromDb.State = OrderHeader.State;
            orderHeaderFromDb.PostalCode = OrderHeader.PostalCode;

            if (!string.IsNullOrEmpty(OrderHeader.Carrier) && orderHeaderFromDb.OrderStatus == SD.StatusShipped)
            {
                orderHeaderFromDb.Carrier = OrderHeader.Carrier;
            }

            if (!string.IsNullOrEmpty(OrderHeader.TrackingNumber) && orderHeaderFromDb.OrderStatus == SD.StatusShipped)
            {
                orderHeaderFromDb.TrackingNumber = OrderHeader.TrackingNumber;
            }

            await this._orderService.UpdateOrderAsync(orderHeaderFromDb);
            TempData["Success"] = "Order Details Updated Successfully";
            return this.RedirectToAction(nameof(Details), new { orderId = orderHeaderFromDb.Id });
        }

        [HttpPost]
        [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
        // public async Task<IActionResult> UpdateOrderDetails(OrderHeader orderHeader)
        public async Task<IActionResult> UpdateOrderStatus(string status)
        {
            var orderHeaderFromDb = await this._orderService.GetOrderByIdAsync(OrderHeader.Id);

            if (orderHeaderFromDb is null)
            {
                TempData["erro"] = "Order not found";
                return this.RedirectToAction(nameof(Index));
            }

            var successMessage = string.Empty;

            switch (status)
            {
                case SD.StatusInProcess:
                    await this._orderService.UpdateOrderStatusAsync(OrderHeader.Id, status);
                    successMessage = "Order processing started successfully.";
                    break;
                case SD.StatusCancelled:
                case SD.StatusRefunded:
                    try
                    {
                        bool refundIssued = await this._orderService.CancelOrderWithRefundAsync(OrderHeader.Id);
                        if (refundIssued)
                        {
                            successMessage = "Order cancelled and refund issued successfully. Funds will be returned to customer within 5-10 business days.";
                        }
                        else
                        {
                            successMessage = "Order cancelled successfully. (No payment was processed)";
                        }
                    }
                    catch (InvalidOperationException ex)
                    {
                        // Business rule violation (e.g., trying to cancel shipped order)
                        TempData["error"] = ex.Message;
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }
                    catch (Stripe.StripeException ex)
                    {
                        // Refund failed - order is still cancelled but admin needs to manually refund
                        TempData["error"] = $"Order cancelled but refund failed: {ex.Message}. Please process refund manually in Stripe Dashboard.";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }

                    break;
                case SD.StatusShipped:
                    if (string.IsNullOrEmpty(OrderHeader.Carrier) || string.IsNullOrEmpty(OrderHeader.TrackingNumber))
                    {
                        TempData["error"] = "Please provide both carrier and tracking number.";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }

                    await this._orderService.UpdateOrderStatusAsync(OrderHeader.Id, status, OrderHeader.Carrier, OrderHeader.TrackingNumber);
                    successMessage = "Order shipped successfully.";
                    break;
                default:
                    TempData["error"] = "Invalid status update.";
                    return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }

            TempData["Success"] = successMessage;
            return this.RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
        }

        #region API CALLS
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(string? status)
        {
            var userId = string.Empty;

            if (!User.IsInRole(SD.RoleAdmin) && !User.IsInRole(SD.RoleEmployee))
            {
                var claimsIdentity = (ClaimsIdentity?)User.Identity;
                userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return this.Unauthorized();
                }
            }

            var orderStatus = status?.ToLowerInvariant() switch
            {
                "pending" => SD.StatusPending,
                "shipped" => SD.StatusShipped,
                "approved" => SD.StatusApproved,
                "processing" => SD.StatusInProcess,
                "completed" => SD.StatusShipped,
                "cancelled" => SD.StatusCancelled,
                _ => null
            };

            var orders = await this._orderService.GetAllOrderAsync(userId, orderStatus, includeUser: true);
            return this.Json(new { data = orders });
        }
        #endregion
    }
}

using BulkyBook.Business.IServices;
using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using System.Globalization;

namespace BulkyBook.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        public OrderService(ApplicationDbContext db, IConfiguration configuration)
        {
            (this._db, this._configuration) = (db, configuration);
        }

        public async Task<bool> CancelOrderWithRefundAsync(int orderId)
        {
            var order = await this._db.OrderHeaders.FindAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order {orderId} not found");
            }

            if (order.OrderStatus == SD.StatusShipped)
            {
                throw new InvalidOperationException("Cannot cancel orders that have already been shipped. Customer must initiate a return instead.");
            }

            // Check if already cancelled or refunded
            if (order.OrderStatus == SD.StatusCancelled || order.OrderStatus == SD.StatusRefunded)
            {
                throw new InvalidOperationException("This order has already been cancelled.");
            }

            bool refundIssued = false;

            if (!string.IsNullOrEmpty(order.PaymentIntentId) && (order.OrderStatus == SD.StatusApproved || order.OrderStatus == SD.StatusInProcess))
            {
                try
                {
                    // Refund
                    var options = new RefundCreateOptions
                    {
                        PaymentIntent = order.PaymentIntentId,
                        Reason = RefundReasons.RequestedByCustomer
                    };

                    var stripeSecretKey = this._configuration.GetSection("Stripe:SecretKey").Value;
                    var client = new StripeClient(stripeSecretKey);
                    var service = client.V1.Refunds;
                    var refund = service.Create(options);

                    if(refund.Status == "succeeded" || refund.Status == "pending")
                    {
                        refundIssued = true;
                        order.OrderStatus = SD.StatusRefunded;
                    }
                }
                catch (StripeException ex)
                {
                    order.OrderStatus = SD.StatusCancelled;
                    await _db.SaveChangesAsync();
                    throw new InvalidOperationException($"Stripe refund failed: {ex.Message}. Order has been cancelled, but refund must be processed manually.", ex);
                }
            }
            else
            {
                order.OrderStatus = SD.StatusCancelled;
            }

            await this._db.SaveChangesAsync();
            return refundIssued;
        }

        public async Task<OrderHeader> CreateOrderAsync(OrderHeader orderHeader)
        {
            this._db.OrderHeaders.Add(orderHeader);
            await this._db.SaveChangesAsync();

            return orderHeader;
        }

        public async Task<string> CreateStripeCheckoutSessionAsync(OrderHeader orderHeader, IEnumerable<ShoppingCart> cartItems, string domain)
        {
            ArgumentNullException.ThrowIfNull(orderHeader);
            if(cartItems?.Any() is not true)// if (cartItems is null || !cartItems.Any()) // if (!(cartItems?.Any() ?? false))
            {
                throw new ArgumentException("Cart items cannot be empty", nameof(cartItems));
            }
            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + $"Customer/cart/OrderConfirmation?id={orderHeader.Id}",
                CancelUrl = domain + "Customer/cart/Index",
                LineItems = [],
                Mode = "payment",
                Metadata = new Dictionary<string, string>()
                    {
                        { "OrderId", orderHeader.Id.ToString(CultureInfo.CurrentCulture) },
                    }
            };

            foreach (var item in cartItems)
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

            await this.UpdateStripePaymentAsync(orderHeader.Id, session.Id, session.PaymentIntentId);
            return session.Url;
        }

        public async Task<IEnumerable<OrderHeader>> GetAllOrderAsync(string? userId = null, string? status = null, bool includeUser = false, bool includeDetails = false)
        {
            var query = this._db.OrderHeaders.AsQueryable();

            if (includeUser)
            {
                query = query.Include(u => u.ApplicationUser);
            }
            if (includeDetails)
            {
                query = query.Include(u => u.OrderDetails).ThenInclude(o => o.Product);
            }
            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(u => u.ApplicationUserId == userId);
            }
            if (!string.IsNullOrEmpty(status) && !status.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                if (status.Equals("cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(u => u.OrderStatus == SD.StatusCancelled || u.OrderStatus == SD.StatusRefunded);
                }
                else
                {
                    query = query.Where(u => u.OrderStatus == status);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<OrderHeader?> GetOrderByIdAsync(int id, bool includeUser = false, bool includeDetails = false)
        {
            var query = this._db.OrderHeaders.AsQueryable();

            if (includeUser)
            {
                query = query.Include(u => u.ApplicationUser);
            }
            if (includeDetails)
            {
                query = query.Include(u => u.OrderDetails).ThenInclude(o => o.Product);
            }

            return await query.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task UpdateOrderAsync(OrderHeader orderHeader)
        {
            this._db.OrderHeaders.Update(orderHeader);
            await this._db.SaveChangesAsync();
        }

        public async Task UpdateOrderStatusAsync(int id, string orderStatus, string? carrier = null, string? trackingNumber = null)
        {
            var order = await this._db.OrderHeaders.FindAsync(id) ?? throw new KeyNotFoundException($"Order {id} not found");

            order.OrderStatus = orderStatus;

            if (orderStatus == SD.StatusShipped)
            {
                order.ShippingDate = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(carrier))
                {
                    order.Carrier = carrier;
                }
                if (!string.IsNullOrEmpty(trackingNumber))
                {
                    order.TrackingNumber = trackingNumber;
                }
            }

            await this._db.SaveChangesAsync();
        }

        public async Task UpdateStripePaymentAsync(int orderId, string sessionId, string paymentIntentId)
        {
            var order = await this._db.OrderHeaders.FindAsync(orderId) ?? throw new KeyNotFoundException($"Order {orderId} not found");

            if (!string.IsNullOrEmpty(sessionId))
            {
                order.SessionId = sessionId;
            }
            if (!string.IsNullOrEmpty(paymentIntentId))
            {
                order.PaymentIntentId = paymentIntentId;
            }

            await this._db.SaveChangesAsync();
        }

        public async Task<bool> VerifyStripePaymentAsync(OrderHeader orderHeader)
        {
            var stripeSecretKey = this._configuration.GetSection("Stripe:SecretKey").Value;
            var client = new StripeClient(stripeSecretKey);
            var service = client.V1.Checkout.Sessions;
            var session = service.Get(orderHeader.SessionId);
            if (session.PaymentStatus.Equals("paid", StringComparison.OrdinalIgnoreCase))
            {
                await this.UpdateStripePaymentAsync(orderHeader.Id, session.Id, session.PaymentIntentId);
                await this.UpdateOrderStatusAsync(orderHeader.Id, SD.StatusApproved);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

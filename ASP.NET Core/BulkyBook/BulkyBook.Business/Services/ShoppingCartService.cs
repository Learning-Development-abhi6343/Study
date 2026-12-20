using BulkyBook.Business.IServices;
using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.Business.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _db;
        public ShoppingCartService(ApplicationDbContext db)
        {
            this._db = db;
        }

        public async Task<ShoppingCart> AddToCartAsync(ShoppingCart cart)
        {
            var existingItem = await this._db.ShoppingCarts.FirstOrDefaultAsync(c => c.ProductId == cart.ProductId && c.ApplicationUserId == cart.ApplicationUserId);

            if (existingItem != null)
            {
                existingItem.Count += cart.Count;

                //this._db.ShoppingCarts.Update(existingItem);
                await this._db.SaveChangesAsync();
                return existingItem;
            }
            else
            {
                await this._db.ShoppingCarts.AddAsync(cart);
                await this._db.SaveChangesAsync();
                return cart;
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cartItems = await this._db.ShoppingCarts.Include(c => c.Product).Where(c => c.ApplicationUserId == userId).ToListAsync();
            this._db.ShoppingCarts.RemoveRange(cartItems);
            await this._db.SaveChangesAsync();
        }

        public async Task<ShoppingCart?> GetCartByIdAsync(int cartId)
        {
            return await this._db.ShoppingCarts.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == cartId);
        }

        public async Task<int> GetCartCountAsync(string userId)
        {
            return await this._db.ShoppingCarts.Where(c => c.ApplicationUserId == userId).SumAsync(c => c.Count);
        }

        public async Task<IEnumerable<ShoppingCart>> GetUserCartItemAsync(string userId)
        {
            return await this._db.ShoppingCarts.Include(c => c.Product).Where(c => c.ApplicationUserId == userId).ToListAsync();
        }

        public async Task UpdateCartAsync(ShoppingCart cart)
        {
            if (cart.Count <= 0)
            {
                //var existingItem = await this._db.ShoppingCarts.FirstOrDefaultAsync(c => c.Id == cart.Id);
                //if (existingItem != null)
                //{
                //    this._db.ShoppingCarts.Remove(existingItem);
                //}

                this._db.ShoppingCarts.Remove(cart);
            }
            else
            {
                this._db.ShoppingCarts.Update(cart);
            }
            await this._db.SaveChangesAsync();
        }
    }
}

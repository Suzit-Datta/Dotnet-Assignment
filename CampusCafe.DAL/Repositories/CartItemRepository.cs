using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context;
        public CartItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartItem?> GetCartItemById(Guid id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task<CartItem?> GetCartItem(Guid cartId, Guid foodItemId)
        {
            return await _context.CartItems.FirstOrDefaultAsync(i => i.CartId == cartId && i.FoodItemId == foodItemId);
        }

        public async Task<List<CartItem>> GetCartItemsByCartId(Guid cartId)
        {
            return await _context.CartItems
                .Include(i => i.FoodItem)
                .Where(i => i.CartId == cartId)
                .ToListAsync();
        }

        public async Task CreateCartItem(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItem(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCartItem(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }
}

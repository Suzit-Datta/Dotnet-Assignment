using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartById(Guid id)
        {
            return await _context.Carts.FindAsync(id);
        }

        public async Task<Cart?> GetCartByCustomerId(Guid customerId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.FoodItem)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task CreateCart(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCart(Cart cart)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
        }
    }
}

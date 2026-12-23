using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _context;
        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OrderItem?> GetOrderItemById(Guid id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId)
        {
            return await _context.OrderItems
                .Include(i => i.FoodItem)
                .Where(i => i.OrderId == orderId)
                .ToListAsync();
        }
    }
}

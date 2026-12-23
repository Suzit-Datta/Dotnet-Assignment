using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class FoodItemRepository : IFoodItemRepository
    {
        private readonly AppDbContext _context;
        public FoodItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FoodItem?> GetFoodItemById(Guid id)
        {
            return await _context.FoodItems.FindAsync(id);
        }

        public async Task<List<FoodItem>> GetAllFoodItems()
        {
            return await _context.FoodItems.ToListAsync();
        }

        public async Task<List<FoodItem>> GetFoodItemsByCafeId(Guid cafeId)
        {
            return await _context.FoodItems.Where(f => f.CafeId == cafeId).ToListAsync();
        }

        public async Task CreateFoodItem(FoodItem foodItem)
        {
            await _context.FoodItems.AddAsync(foodItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFoodItem(FoodItem foodItem)
        {
            _context.FoodItems.Update(foodItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFoodItem(FoodItem foodItem)
        {
            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();
        }
    }
}

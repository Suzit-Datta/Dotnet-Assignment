using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public class FoodItemService : IFoodItemService
    {
        private readonly IFoodItemRepository _repository;
        public FoodItemService(IFoodItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<FoodItem?> GetFoodItemById(Guid id)
        {
            return await _repository.GetFoodItemById(id);
        }

        public async Task<List<FoodItem>> GetAllFoodItems()
        {
            return await _repository.GetAllFoodItems();
        }

        public async Task<FoodItem> CreateFoodItem(FoodItem foodItem)
        {
            foodItem.Id = Guid.NewGuid();
            foodItem.IsApproved = false;
            await _repository.CreateFoodItem(foodItem);
            return foodItem;
        }

        public async Task<FoodItem?> UpdateFoodItem(Guid id, FoodItem foodItem)
        {
            var existingFoodItem = await _repository.GetFoodItemById(id);
            if (existingFoodItem is null)
            {
                return null;
            }

            existingFoodItem.Name = foodItem.Name;
            existingFoodItem.Price = foodItem.Price;
            existingFoodItem.Description = foodItem.Description;

            await _repository.UpdateFoodItem(existingFoodItem);
            return existingFoodItem;
        }

        public async Task<bool> DeleteFoodItem(Guid id)
        {
            var existingFoodItem = await _repository.GetFoodItemById(id);
            if (existingFoodItem is null)
            {
                return false;
            }

            await _repository.DeleteFoodItem(existingFoodItem);
            return true;
        }
    }
}

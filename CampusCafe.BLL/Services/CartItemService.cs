using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _repository;
        private readonly IFoodItemRepository _foodItemRepository;
        public CartItemService(ICartItemRepository repository, IFoodItemRepository foodItemRepository)
        {
            _repository = repository;
            _foodItemRepository = foodItemRepository;
        }

        public async Task<List<CartItem>> GetCartItemsByCartId(Guid cartId)
        {
            return await _repository.GetCartItemsByCartId(cartId);
        }

        public async Task<CartItem> AddCartItem(Guid cartId, Guid foodItemId, int quantity)
        {
            if (quantity < 1)
            {
                throw new InvalidOperationException("Quantity must be at least 1.");
            }

            if (await _foodItemRepository.GetFoodItemById(foodItemId) is null)
            {
                throw new InvalidOperationException("Food item not found.");
            }

            // Already in the cart: increase the quantity instead of adding a second row
            var existingItem = await _repository.GetCartItem(cartId, foodItemId);
            if (existingItem is not null)
            {
                existingItem.Quantity += quantity;
                await _repository.UpdateCartItem(existingItem);
                return existingItem;
            }

            var cartItem = new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cartId,
                FoodItemId = foodItemId,
                Quantity = quantity
            };
            await _repository.CreateCartItem(cartItem);
            return cartItem;
        }

        public async Task<CartItem?> UpdateQuantity(Guid id, int quantity)
        {
            if (quantity < 1)
            {
                throw new InvalidOperationException("Quantity must be at least 1.");
            }

            var existingItem = await _repository.GetCartItemById(id);
            if (existingItem is null)
            {
                return null;
            }

            existingItem.Quantity = quantity;
            await _repository.UpdateCartItem(existingItem);
            return existingItem;
        }

        public async Task<bool> DeleteCartItem(Guid id)
        {
            var existingItem = await _repository.GetCartItemById(id);
            if (existingItem is null)
            {
                return false;
            }

            await _repository.DeleteCartItem(existingItem);
            return true;
        }
    }
}

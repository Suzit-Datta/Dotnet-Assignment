using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;
        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<Cart?> GetCartByCustomerId(Guid customerId)
        {
            return await _repository.GetCartByCustomerId(customerId);
        }

        // A customer has only one cart, so return it if it already exists
        public async Task<Cart> CreateCart(Guid customerId)
        {
            var existingCart = await _repository.GetCartByCustomerId(customerId);
            if (existingCart is not null)
            {
                return existingCart;
            }

            var cart = new Cart { Id = Guid.NewGuid(), CustomerId = customerId };
            await _repository.CreateCart(cart);
            return cart;
        }

        public async Task<bool> DeleteCart(Guid id)
        {
            var existingCart = await _repository.GetCartById(id);
            if (existingCart is null)
            {
                return false;
            }

            await _repository.DeleteCart(existingCart);
            return true;
        }
    }
}

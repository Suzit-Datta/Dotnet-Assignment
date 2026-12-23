using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IFoodItemRepository _foodItemRepository;
        public OrderService(IOrderRepository repository, IFoodItemRepository foodItemRepository)
        {
            _repository = repository;
            _foodItemRepository = foodItemRepository;
        }

        public async Task<Order?> GetOrderById(Guid id)
        {
            return await _repository.GetOrderById(id);
        }

        public async Task<List<Order>> GetOrdersByCustomerId(Guid customerId)
        {
            return await _repository.GetOrdersByCustomerId(customerId);
        }

        public async Task<List<Order>> GetOrdersByCafeId(Guid cafeId)
        {
            return await _repository.GetOrdersByCafeId(cafeId);
        }

        public async Task<Order?> UpdateOrderStatus(Guid id, string status)
        {
            var existingOrder = await _repository.GetOrderById(id);
            if (existingOrder is null)
            {
                return null;
            }

            existingOrder.Status = status;
            await _repository.UpdateOrder(existingOrder);
            return existingOrder;
        }

        public async Task<Order> CreateOrder(Guid customerId, Guid cafeId, List<OrderItem> items)
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException("An order needs at least one item.");
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                CafeId = cafeId
            };

            foreach (var item in items)
            {
                if (item.Quantity < 1)
                {
                    throw new InvalidOperationException("Quantity must be at least 1.");
                }

                var foodItem = await _foodItemRepository.GetFoodItemById(item.FoodItemId);
                if (foodItem is null || foodItem.CafeId != cafeId)
                {
                    throw new InvalidOperationException("This food item is not on this cafe's menu.");
                }

                // The price comes from the database, never from the request
                order.OrderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    FoodItemId = foodItem.Id,
                    Quantity = item.Quantity,
                    UnitPrice = foodItem.Price
                });
            }

            order.TotalAmount = order.OrderItems.Sum(i => i.UnitPrice * i.Quantity);

            await _repository.CreateOrder(order);
            return order;
        }
    }
}

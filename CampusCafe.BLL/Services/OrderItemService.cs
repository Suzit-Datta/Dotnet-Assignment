using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    // Read only: order items are created by OrderService, which also sets the price and total
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _repository;
        public OrderItemService(IOrderItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<OrderItem?> GetOrderItemById(Guid id)
        {
            return await _repository.GetOrderItemById(id);
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId)
        {
            return await _repository.GetOrderItemsByOrderId(orderId);
        }
    }
}

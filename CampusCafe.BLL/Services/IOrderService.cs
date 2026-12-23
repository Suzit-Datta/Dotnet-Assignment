using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface IOrderService
    {
        Task<Order?> GetOrderById(Guid id);
        Task<List<Order>> GetOrdersByCustomerId(Guid customerId);
        Task<List<Order>> GetOrdersByCafeId(Guid cafeId);
        Task<Order> CreateOrder(Guid customerId, Guid cafeId, List<OrderItem> items);
        Task<Order?> UpdateOrderStatus(Guid id, string status);
    }
}

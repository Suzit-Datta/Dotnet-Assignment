using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetOrderById(Guid id);
        Task<List<Order>> GetOrdersByCustomerId(Guid customerId);
        Task<List<Order>> GetOrdersByCafeId(Guid cafeId);
        Task CreateOrder(Order order);
        Task UpdateOrder(Order order);
    }
}

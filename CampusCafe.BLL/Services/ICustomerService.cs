using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.BLL.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetCustomers();
        Task<Customer?> GetCustomerById(Guid id);
        Task<Customer?> GetCustomerByEmail(string email);
        Task<Customer> CreateCustomer(Customer customer);
        Task<Customer?> UpdateCustomer(Guid id, Customer updatedCustomer);
    }
}

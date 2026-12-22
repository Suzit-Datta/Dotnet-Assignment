using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetCustomers();
        Task<Customer?> GetCustomerById(Guid id);
        Task<Customer?> GetCustomerByEmail(string email);
        Task CreateCustomer(Customer customer);
        Task UpdateCustomer(Customer customer);
    }
}

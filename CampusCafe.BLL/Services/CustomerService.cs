using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;

namespace CampusCafe.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<Customer>> GetCustomers()
        {
            return await _customerRepository.GetCustomers();
        }

        public async Task<Customer?> GetCustomerById(Guid id)
        {
            return await _customerRepository.GetCustomerById(id);
        }

        public async Task<Customer?> GetCustomerByEmail(string email)
        {
            return await _customerRepository.GetCustomerByEmail(email);
        }

        public async Task<Customer> CreateCustomer(Customer customer)
        {
            var existingCustomer = await _customerRepository.GetCustomerByEmail(customer.Email);
            if (existingCustomer is not null)
            {
                throw new InvalidOperationException("A customer with this email already exists.");
            }

            customer.Id = Guid.NewGuid();

            await _customerRepository.CreateCustomer(customer);
            return customer;
        }

        public async Task<Customer?> UpdateCustomer(Guid id, Customer updatedCustomer)
        {
            var existingCustomer = await _customerRepository.GetCustomerById(id);
            if (existingCustomer is null)
            {
                return null;
            }

            var customerWithEmail = await _customerRepository.GetCustomerByEmail(updatedCustomer.Email);
            if (customerWithEmail is not null && customerWithEmail.Id != id)
            {
                throw new InvalidOperationException("A customer with this email already exists.");
            }

            existingCustomer.Name = updatedCustomer.Name;
            existingCustomer.Email = updatedCustomer.Email;
            existingCustomer.PasswordHash = updatedCustomer.PasswordHash;
            existingCustomer.StudentId = updatedCustomer.StudentId;

            await _customerRepository.UpdateCustomer(existingCustomer);
            return existingCustomer;
        }
    }
}

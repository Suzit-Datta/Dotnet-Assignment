using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;
using CampusCafe.DAL.EF;

namespace CampusCafe.BLL.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;
        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }

        public async Task<Admin?> GetAdminById(Guid id)
        {
            return await _repository.GetAdminById(id);
        }

        public async Task<Admin?> GetAdminByEmail(string email)
        {
            return await _repository.GetAdminByEmail(email);
        }

        public async Task<Admin> CreateAdmin(Admin admin)
        {
            var existingAdmin = await _repository.GetAdminByEmail(admin.Email);
            if(existingAdmin != null)
            {
                throw new InvalidOperationException("The admin with this email exits");
            }

            admin.Id = Guid.NewGuid();
            await _repository.CreateAdmin(admin);
            return admin;
        }

        public async Task<Admin?> UpdateAdmin(Guid id, Admin admin)
        {
            var existingAdmin = await _repository.GetAdminById(id);
            if (existingAdmin is null)
            {
                return null;
            }
            var existingEmail = await _repository.GetAdminByEmail(admin.Email);
            if (existingEmail is not null && existingEmail.Id != id)
            {
                throw new InvalidOperationException("A admin with this email already exists.");
            }

            existingAdmin.Name = admin.Name;
            existingAdmin.Email = admin.Email;
            existingAdmin.PasswordHash = admin.PasswordHash;

            await _repository.UpdateAdmin(existingAdmin);
            return existingAdmin;
        }
    }
}

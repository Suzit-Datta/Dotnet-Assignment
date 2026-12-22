using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;
        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Admin?> GetAdminById(Guid id)
        {
            return await _context.Admins.FindAsync(id);
        }
        public async Task<Admin?> GetAdminByEmail(string email)
        {
            return await _context.Admins.FirstOrDefaultAsync(c => c.Email == email);
        }
        public async Task CreateAdmin(Admin admin)
        {
            await _context.Admins.AddAsync(admin);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAdmin(Admin admin)
        {
            _context.Admins.Update(admin);
            await _context.SaveChangesAsync();
        }

    }
}

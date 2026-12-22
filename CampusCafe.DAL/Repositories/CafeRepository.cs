using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusCafe.DAL.Repositories
{
    public class CafeRepository : ICafeRepository
    {
        private readonly AppDbContext _context;

        public CafeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cafe>> GetCafes()
        {
            return await _context.Cafes.ToListAsync();
        }

        public async Task<Cafe?> GetCafeById(Guid id)
        {
            return await _context.Cafes.FindAsync(id);
        }
        public async Task<Cafe?> GetCafeByEmail(string email)
        {
            return await _context.Cafes.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task CreateCafe(Cafe cafe)
        {
            await _context.Cafes.AddAsync(cafe);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCafe(Cafe cafe)
        {
            _context.Cafes.Update(cafe);
            await _context.SaveChangesAsync();
        }
    }
}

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
        public async Task CreateUser(Cafe cafe)
        {
            await _context.Users.AddAsync(cafe);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Cafe>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

    }
}

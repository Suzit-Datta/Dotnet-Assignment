using CampusCafe.DAL.EF;
using CampusCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _context;
        public ProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Profile?> GetProfileById(Guid id)
        {
            return await _context.Profiles.FindAsync(id);
        }

        public async Task<Profile?> GetProfileByAdminId(Guid adminId)
        {
            return await _context.Profiles.FirstOrDefaultAsync(p => p.AdminId == adminId);
        }

        public async Task<Profile?> GetProfileByCafeId(Guid cafeId)
        {
            return await _context.Profiles.FirstOrDefaultAsync(p => p.CafeId == cafeId);
        }

        public async Task<Profile?> GetProfileByCustomerId(Guid customerId)
        {
            return await _context.Profiles.FirstOrDefaultAsync(p => p.CustomerId == customerId);
        }

        public async Task CreateProfile(Profile profile)
        {
            await _context.Profiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProfile(Profile profile)
        {
            _context.Profiles.Update(profile);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProfile(Profile profile)
        {
            _context.Profiles.Remove(profile);
            await _context.SaveChangesAsync();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;

namespace CampusCafe.BLL.Services
{
    public class CafeService : ICafeService
    {
        private readonly ICafeRepository _cafeRepository;

        public CafeService(ICafeRepository cafeRepository)
        {
            _cafeRepository = cafeRepository;
        }

        public async Task<IEnumerable<Cafe>> GetCafes()
        {
            return await _cafeRepository.GetCafes();
        }

        public async Task<Cafe?> GetCafeById(Guid id)
        {
            return await _cafeRepository.GetCafeById(id);
        }

        public async Task<Cafe?> GetCafeByEmail(string email)
        {
            return await _cafeRepository.GetCafeByEmail(email);
        }

        public async Task<Cafe> CreateCafe(Cafe cafe)
        {
            var existingCafe = await _cafeRepository.GetCafeByEmail(cafe.Email);
            if (existingCafe is not null)
            {
                throw new InvalidOperationException("A cafe with this email already exists.");
            }

            cafe.Id = Guid.NewGuid();
            cafe.IsApproved = false;

            await _cafeRepository.CreateCafe(cafe);
            return cafe;
        }

        public async Task<Cafe?> UpdateCafe(Guid id, Cafe updatedCafe)
        {
            var existingCafe = await _cafeRepository.GetCafeById(id);
            if (existingCafe is null)
            {
                return null;
            }

            existingCafe.CafeName = updatedCafe.CafeName;
            existingCafe.Email = updatedCafe.Email;
            existingCafe.PasswordHash = updatedCafe.PasswordHash;
            existingCafe.IsApproved = updatedCafe.IsApproved;

            await _cafeRepository.UpdateCafe(existingCafe);
            return existingCafe;
        }
    }
}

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

        public async Task<bool> ApproveCafe(Guid id)
        {
            var cafe = await _cafeRepository.GetCafeById(id);
            if (cafe is null)
            {
                return false;
            }

            cafe.IsApproved = true;
            await _cafeRepository.UpdateCafe(cafe);
            return true;
        }

        public async Task<Cafe?> UpdateCafe(Guid id, Cafe updatedCafe)
        {
            var existingCafe = await _cafeRepository.GetCafeById(id);
            if (existingCafe is null)
            {
                return null;
            }

            var cafeWithEmail = await _cafeRepository.GetCafeByEmail(updatedCafe.Email);
            if (cafeWithEmail is not null && cafeWithEmail.Id != id)
            {
                throw new InvalidOperationException("A cafe with this email already exists.");
            }

            existingCafe.CafeName = updatedCafe.CafeName;
            existingCafe.Email = updatedCafe.Email;
            existingCafe.PasswordHash = updatedCafe.PasswordHash;

            await _cafeRepository.UpdateCafe(existingCafe);
            return existingCafe;
        }
    }
}

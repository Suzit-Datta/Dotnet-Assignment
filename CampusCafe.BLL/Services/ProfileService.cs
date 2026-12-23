using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _repository;
        public ProfileService(IProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<Profile?> GetProfileById(Guid id)
        {
            return await _repository.GetProfileById(id);
        }

        public async Task<Profile?> GetProfileByAdminId(Guid adminId)
        {
            return await _repository.GetProfileByAdminId(adminId);
        }

        public async Task<Profile?> GetProfileByCafeId(Guid cafeId)
        {
            return await _repository.GetProfileByCafeId(cafeId);
        }

        public async Task<Profile?> GetProfileByCustomerId(Guid customerId)
        {
            return await _repository.GetProfileByCustomerId(customerId);
        }

        public async Task<Profile> CreateProfile(Profile profile)
        {
            var ownerCount = new[] { profile.AdminId, profile.CafeId, profile.CustomerId }.Count(id => id.HasValue);
            if (ownerCount != 1)
            {
                throw new InvalidOperationException("A profile must belong to exactly one admin, cafe or customer.");
            }

            var existingProfile =
                profile.AdminId is Guid adminId ? await _repository.GetProfileByAdminId(adminId)
                : profile.CafeId is Guid cafeId ? await _repository.GetProfileByCafeId(cafeId)
                : await _repository.GetProfileByCustomerId(profile.CustomerId!.Value);
            if (existingProfile is not null)
            {
                throw new InvalidOperationException("This account already has a profile.");
            }

            profile.Id = Guid.NewGuid();
            await _repository.CreateProfile(profile);
            return profile;
        }

        public async Task<Profile?> UpdateProfile(Guid id, Profile profile)
        {
            var existingProfile = await _repository.GetProfileById(id);
            if (existingProfile is null)
            {
                return null;
            }

            // The owner never changes
            existingProfile.PhoneNumber = profile.PhoneNumber;
            existingProfile.Address = profile.Address;

            await _repository.UpdateProfile(existingProfile);
            return existingProfile;
        }

        public async Task<bool> DeleteProfile(Guid id)
        {
            var existingProfile = await _repository.GetProfileById(id);
            if (existingProfile is null)
            {
                return false;
            }

            await _repository.DeleteProfile(existingProfile);
            return true;
        }
    }
}

using CampusCafe.BLL.Services;
using CampusCafe.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace CampusCafe.BLL.Auth
{
    public class AuthService : IAuthService
    {
        // The hasher doesn't use the user object, so one instance serves all three account types
        private static readonly PasswordHasher<object> Hasher = new();
        private static readonly object User = new();

        private readonly ICafeService _cafeService;
        private readonly ICustomerService _customerService;
        private readonly IAdminService _adminService;

        public AuthService(ICafeService cafeService, ICustomerService customerService, IAdminService adminService)
        {
            _cafeService = cafeService;
            _customerService = customerService;
            _adminService = adminService;
        }

        public async Task<Cafe> RegisterCafe(string cafeName, string email, string password)
        {
            return await _cafeService.CreateCafe(new Cafe
            {
                CafeName = cafeName,
                Email = email,
                PasswordHash = Hasher.HashPassword(User, password)
            });
        }

        public async Task<Customer> RegisterCustomer(string name, string email, string password, string studentId)
        {
            return await _customerService.CreateCustomer(new Customer
            {
                Name = name,
                Email = email,
                PasswordHash = Hasher.HashPassword(User, password),
                StudentId = studentId
            });
        }

        public async Task EnsureAdmin(string email, string password)
        {
            if (await _adminService.GetAdminByEmail(email) is not null)
            {
                return;
            }

            await _adminService.CreateAdmin(new Admin
            {
                Name = "Admin",
                Email = email,
                PasswordHash = Hasher.HashPassword(User, password)
            });
        }

        public async Task<LoginResult> Login(string email, string password, string role)
        {
            var failed = new LoginResult(LoginStatus.InvalidCredentials);

            switch (role)
            {
                case "Admin":
                    var admin = await _adminService.GetAdminByEmail(email);
                    return admin is not null && PasswordMatches(admin.PasswordHash, password)
                        ? new LoginResult(LoginStatus.Success, admin.Id, admin.Name, admin.Email, role)
                        : failed;

                case "Cafe":
                    var cafe = await _cafeService.GetCafeByEmail(email);
                    if (cafe is null || !PasswordMatches(cafe.PasswordHash, password))
                    {
                        return failed;
                    }

                    // Checked after the password, so only the owner learns the approval state
                    return cafe.IsApproved
                        ? new LoginResult(LoginStatus.Success, cafe.Id, cafe.CafeName, cafe.Email, role)
                        : new LoginResult(LoginStatus.CafeNotApproved);

                case "Customer":
                    var customer = await _customerService.GetCustomerByEmail(email);
                    return customer is not null && PasswordMatches(customer.PasswordHash, password)
                        ? new LoginResult(LoginStatus.Success, customer.Id, customer.Name, customer.Email, role)
                        : failed;

                default:
                    return failed;
            }
        }

        public async Task<Admin?> UpdateAdmin(Guid id, string name, string email, string? currentPassword, string? newPassword)
        {
            var admin = await _adminService.GetAdminById(id);
            if (admin is null)
            {
                return null;
            }

            return await _adminService.UpdateAdmin(id, new Admin
            {
                Name = name,
                Email = email,
                PasswordHash = NewHashOrCurrent(admin.PasswordHash, currentPassword, newPassword)
            });
        }

        public async Task<Cafe?> UpdateCafe(Guid id, string cafeName, string email, string? currentPassword, string? newPassword)
        {
            var cafe = await _cafeService.GetCafeById(id);
            if (cafe is null)
            {
                return null;
            }

            return await _cafeService.UpdateCafe(id, new Cafe
            {
                CafeName = cafeName,
                Email = email,
                PasswordHash = NewHashOrCurrent(cafe.PasswordHash, currentPassword, newPassword)
            });
        }

        public async Task<Customer?> UpdateCustomer(Guid id, string name, string email, string studentId, string? currentPassword, string? newPassword)
        {
            var customer = await _customerService.GetCustomerById(id);
            if (customer is null)
            {
                return null;
            }

            return await _customerService.UpdateCustomer(id, new Customer
            {
                Name = name,
                Email = email,
                StudentId = studentId,
                PasswordHash = NewHashOrCurrent(customer.PasswordHash, currentPassword, newPassword)
            });
        }

        // No new password keeps the old hash; changing it needs the current password
        private static string NewHashOrCurrent(string currentHash, string? currentPassword, string? newPassword)
        {
            if (string.IsNullOrEmpty(newPassword))
            {
                return currentHash;
            }

            if (string.IsNullOrEmpty(currentPassword) || !PasswordMatches(currentHash, currentPassword))
            {
                throw new InvalidOperationException("Current password is wrong.");
            }

            return Hasher.HashPassword(User, newPassword);
        }

        private static bool PasswordMatches(string hash, string password)
        {
            try
            {
                return Hasher.VerifyHashedPassword(User, hash, password) != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;   // the stored value is not a hash
            }
        }
    }
}

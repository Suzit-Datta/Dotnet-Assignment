using CampusCafe.DAL.Models;

namespace CampusCafe.BLL.Auth
{
    public enum LoginStatus { Success, InvalidCredentials, CafeNotApproved }

    public record LoginResult(LoginStatus Status, Guid Id = default, string Name = "", string Email = "", string Role = "");

    public interface IAuthService
    {
        Task<Cafe> RegisterCafe(string cafeName, string email, string password);
        Task<Customer> RegisterCustomer(string name, string email, string password, string studentId);
        Task EnsureAdmin(string email, string password);
        Task<LoginResult> Login(string email, string password, string role);
        Task<Admin?> UpdateAdmin(Guid id, string name, string email, string? currentPassword, string? newPassword);
        Task<Cafe?> UpdateCafe(Guid id, string cafeName, string email, string? currentPassword, string? newPassword);
        Task<Customer?> UpdateCustomer(Guid id, string name, string email, string studentId, string? currentPassword, string? newPassword);
    }
}

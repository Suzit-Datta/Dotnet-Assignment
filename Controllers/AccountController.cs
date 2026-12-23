using System.Security.Claims;
using CampusCafe.BLL.Auth;
using CampusCafe.DTOs.Admin;
using CampusCafe.DTOs.Cafe;
using CampusCafe.DTOs.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    // Each user updates only their own account: the ID comes from the token, never from the request
    [ApiController]
    [Route("api/account")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = "Admin")]
        [HttpPut("admin")]
        public async Task<IActionResult> UpdateAdmin(UpdateAdminDto dto)
        {
            try
            {
                var admin = await _authService.UpdateAdmin(CurrentUserId, dto.Name, dto.Email, dto.CurrentPassword, dto.NewPassword);
                if (admin is null)
                {
                    return NotFound();
                }

                return Ok(new AdminResponseDto { Id = admin.Id, Name = admin.Name, Email = admin.Email });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Cafe")]
        [HttpPut("cafe")]
        public async Task<IActionResult> UpdateCafe(UpdateCafeDto dto)
        {
            try
            {
                var cafe = await _authService.UpdateCafe(CurrentUserId, dto.CafeName, dto.Email, dto.CurrentPassword, dto.NewPassword);
                if (cafe is null)
                {
                    return NotFound();
                }

                return Ok(new CafeResponseDto { Id = cafe.Id, CafeName = cafe.CafeName, Email = cafe.Email, IsApproved = cafe.IsApproved });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Customer")]
        [HttpPut("customer")]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto dto)
        {
            try
            {
                var customer = await _authService.UpdateCustomer(CurrentUserId, dto.Name, dto.Email, dto.StudentId, dto.CurrentPassword, dto.NewPassword);
                if (customer is null)
                {
                    return NotFound();
                }

                return Ok(new CustomerResponseDto { Id = customer.Id, Name = customer.Name, Email = customer.Email, StudentId = customer.StudentId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

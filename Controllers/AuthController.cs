using CampusCafe.BLL.Auth;
using CampusCafe.DTOs.Auth;
using CampusCafe.DTOs.Cafe;
using CampusCafe.DTOs.Customer;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtTokenService _tokenService;
        public AuthController(IAuthService authService, IJwtTokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("register/cafe")]
        public async Task<IActionResult> RegisterCafe(RegisterCafeDto dto)
        {
            try
            {
                var cafe = await _authService.RegisterCafe(dto.CafeName, dto.Email, dto.Password);
                return StatusCode(StatusCodes.Status201Created, new CafeResponseDto
                {
                    Id = cafe.Id,
                    CafeName = cafe.CafeName,
                    Email = cafe.Email,
                    IsApproved = cafe.IsApproved
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("register/customer")]
        public async Task<IActionResult> RegisterCustomer(RegisterCustomerDto dto)
        {
            try
            {
                var customer = await _authService.RegisterCustomer(dto.Name, dto.Email, dto.Password, dto.StudentId);
                return StatusCode(StatusCodes.Status201Created, new CustomerResponseDto
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Email = customer.Email,
                    StudentId = customer.StudentId
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.Login(dto.Email, dto.Password, dto.Role);

            if (result.Status == LoginStatus.InvalidCredentials)
            {
                return Unauthorized(new { message = "Wrong email or password." });
            }

            if (result.Status == LoginStatus.CafeNotApproved)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Your cafe is waiting for admin approval." });
            }

            var (token, expiresAt) = _tokenService.CreateToken(result);
            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                Id = result.Id,
                Name = result.Name,
                Email = result.Email,
                Role = result.Role
            });
        }
    }
}

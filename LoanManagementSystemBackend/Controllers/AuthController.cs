using Microsoft.AspNetCore.Mvc;
using LoanManagementSystemBackend.Repositories;
using LoanManagementSystemBackend.ViewModels;
using LoanManagementSystemBackend.Services;
using LoanManagementSystemBackend.Models;
using BCrypt.Net;
using System.Security.Claims;

namespace LoanManagementSystemBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;

        public AuthController(IUserRepository userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            var existingUser = await _userRepository.GetByEmailAsync(model.Email);
            if (existingUser != null)
                return BadRequest("User already exists");

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                IsApproved = model.Role == "Admin" // Auto approve admin
            };

            await _userRepository.CreateAsync(user);

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            var user = await _userRepository.GetByEmailAsync(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash!) || !user.IsApproved || !user.IsEnabled)
                return Unauthorized(new ApiResponse { Success = false, Message = "Invalid credentials, unapproved, or disabled user" });

            var token = _jwtService.GenerateToken(user);

            return Ok(new ApiResponse<object> { Success = true, Data = new { Token = token, Role = user.Role } });
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId)) return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return NotFound(new ApiResponse { Success = false, Message = "User not found" });

            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
                return BadRequest(new ApiResponse { Success = false, Message = "Current password incorrect" });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await _userRepository.UpdateAsync(user);

            return Ok(new ApiResponse { Success = true, Message = "Password changed successfully" });
        }
    }
}

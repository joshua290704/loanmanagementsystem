using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;
using System.Security.Claims;
using LoanManagementSystemBackend.ViewModels;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystemBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IFeedbackQuestionRepository _feedbackQuestionRepository;

        public CustomerController(ILoanRepository loanRepository, IUserRepository userRepository, IFeedbackRepository feedbackRepository, IFeedbackQuestionRepository feedbackQuestionRepository)
        {
            _loanRepository = loanRepository;
            _userRepository = userRepository;
            _feedbackRepository = feedbackRepository;
            _feedbackQuestionRepository = feedbackQuestionRepository;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
                return Ok(new ApiResponse<User> { Success = true, Data = user });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
                user.Name = model.Name;
                await _userRepository.UpdateAsync(user);
                return Ok(new ApiResponse { Success = true, Message = "Profile updated" });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
                if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
                    return BadRequest(new ApiResponse { Success = false, Message = "Current password incorrect" });
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                await _userRepository.UpdateAsync(user);
                return Ok(new ApiResponse { Success = true, Message = "Password changed" });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpPost("feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var feedback = new LoanManagementSystemBackend.Models.Feedback { UserId = userId, Message = model.Message };
                var created = await _feedbackRepository.CreateAsync(feedback);
                return Ok(new ApiResponse { Success = true, Message = "Feedback submitted", Data = created });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

[HttpGet("feedback/questions")]
        public async Task<IActionResult> GetFeedbackQuestions()
        {
            var questions = await _feedbackQuestionRepository.GetAllAsync();
        var questionTexts = questions.Where(q => q.IsActive).Select(q => q.QuestionText).ToArray();
            return Ok(new ApiResponse<string[]> { Success = true, Data = questionTexts });
        }

        [HttpPost("apply-loan")]
        public async Task<IActionResult> ApplyLoan([FromBody] Loan loan)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                loan.CustomerId = userId;
                var createdLoan = await _loanRepository.CreateAsync(loan);
                return Ok(new ApiResponse<Loan> { Success = true, Data = createdLoan });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

[HttpGet("my-loans")]
        public async Task<IActionResult> GetMyLoans()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var loans = await _loanRepository.GetByCustomerIdAsync(userId);
                return Ok(new ApiResponse<IEnumerable<Loan>> { Success = true, Data = loans });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                var loans = await _loanRepository.GetByCustomerIdAsync(userId);
                var totalLoans = loans.Count();
                var pendingLoans = loans.Count(l => l.Status.ToString() == "Pending");
                var approvedLoans = loans.Count(l => l.Status.ToString() == "Approved");
                var rejectedLoans = loans.Count(l => l.Status.ToString() == "Rejected");

                var stats = new DashboardStatsViewModel
                {
                    TotalLoans = totalLoans,
                    PendingLoans = pendingLoans,
                    ApprovedLoans = approvedLoans,
                    RejectedLoans = rejectedLoans,
                    TotalUsers = 0 // not applicable for customer
                };
                return Ok(new ApiResponse<DashboardStatsViewModel> { Success = true, Data = stats });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }
    }
}

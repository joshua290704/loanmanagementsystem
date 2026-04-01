using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystemBackend.Repositories;
using System.Security.Claims;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.ViewModels;

namespace LoanManagementSystemBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IVerificationRepository _verificationRepository;
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IHelpRepository _helpRepository;
        private readonly IFeedbackQuestionRepository _feedbackQuestionRepository;

        public AdminController(IUserRepository userRepository, ILoanRepository loanRepository, IVerificationRepository verificationRepository,
            IFeedbackRepository feedbackRepository, IHelpRepository helpRepository, IFeedbackQuestionRepository feedbackQuestionRepository)
        {
            _userRepository = userRepository;
            _loanRepository = loanRepository;
            _verificationRepository = verificationRepository;
            _feedbackRepository = feedbackRepository;
            _helpRepository = helpRepository;
            _feedbackQuestionRepository = feedbackQuestionRepository;
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _loanRepository.GetDashboardStatsAsync();
            return Ok(new ApiResponse<DashboardStatsViewModel> { Success = true, Data = stats });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<User>> { Success = true, Data = users });
        }

        [HttpPut("users/{id}/approve")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            var success = await _userRepository.ApproveUserAsync(id, true);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
            return Ok(new ApiResponse { Success = true, Message = "User approved" });
        }

        [HttpPut("users/{id}/reject")]
        public async Task<IActionResult> RejectUser(int id)
        {
            var success = await _userRepository.ApproveUserAsync(id, false);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
            return Ok(new ApiResponse { Success = true, Message = "User rejected" });
        }

        [HttpGet("loans")]
        public async Task<IActionResult> GetLoans([FromQuery] string? status = null)
        {
            IEnumerable<Loan> loans;
            if (!string.IsNullOrEmpty(status))
            {
                var allLoans = await _loanRepository.GetAllAsync();
                loans = allLoans.Where(l => l.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                loans = await _loanRepository.GetAllAsync();
            }
            return Ok(new ApiResponse<IEnumerable<Loan>> { Success = true, Data = loans });
        }

        [HttpPost("assign-officer")]
        public async Task<IActionResult> AssignOfficer([FromBody] AssignOfficerViewModel model)
        {
            var loan = await _loanRepository.GetByIdAsync(model.LoanId);
            if (loan == null) return NotFound(new ApiResponse { Success = false, Message = "Loan not found" });

            loan.AssignedOfficerId = model.OfficerId;
            await _loanRepository.UpdateAsync(loan);
            return Ok(new ApiResponse { Success = true, Message = "Officer assigned successfully" });
        }

        [HttpGet("officers")]
        public async Task<IActionResult> GetOfficers()
        {
            var officers = await _userRepository.GetOfficersAsync();
            return Ok(new ApiResponse<IEnumerable<User>> { Success = true, Data = officers });
        }

        [HttpPut("users/{id}/enable")]
        public async Task<IActionResult> EnableUser(int id, [FromQuery] bool enabled = true)
        {
            var success = await _userRepository.EnableUserAsync(id, enabled);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "User not found" });
            return Ok(new ApiResponse { Success = true, Message = $"User {(enabled ? "enabled" : "disabled")}" });
        }

        [HttpGet("verifications")]
        public async Task<IActionResult> GetVerifications([FromQuery] string? type = null)
        {
            var verifications = await _verificationRepository.GetAllAsync();
            if (!string.IsNullOrEmpty(type))
            {
                verifications = verifications.Where(v => v.VerificationType.Equals(type, StringComparison.OrdinalIgnoreCase));
            }
            return Ok(new ApiResponse<IEnumerable<Verification>> { Success = true, Data = verifications });
        }

        [HttpPut("verifications/{id}")]
        public async Task<IActionResult> UpdateVerification(int id, [FromBody] Verification verification)
        {
            var existing = await _verificationRepository.GetByIdAsync(id);
            if (existing == null) return NotFound(new ApiResponse { Success = false, Message = "Verification not found" });
            existing.Remarks = verification.Remarks;
            existing.Status = verification.Status;
            existing.VerificationType = verification.VerificationType;
            await _verificationRepository.UpdateAsync(existing);
            return Ok(new ApiResponse { Success = true, Message = "Verification updated" });
        }

        [HttpDelete("verifications/{id}")]
        public async Task<IActionResult> DeleteVerification(int id)
        {
            var success = await _verificationRepository.DeleteAsync(id);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "Verification not found" });
            return Ok(new ApiResponse { Success = true, Message = "Verification deleted" });
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _userRepository.GetCustomersAsync();
            return Ok(new ApiResponse<IEnumerable<User>> { Success = true, Data = customers });
        }

        [HttpPost("assign-background")]
        public async Task<IActionResult> AssignBackgroundOfficer([FromBody] AssignOfficerViewModel model)
        {
            var loan = await _loanRepository.GetByIdAsync(model.LoanId);
            if (loan == null) return NotFound(new ApiResponse { Success = false, Message = "Loan not found" });

            var verification = new Verification
            {
                LoanId = model.LoanId,
                OfficerId = model.OfficerId,
                VerificationType = "Background",
                Remarks = "Background verification assigned",
                Status = LoanStatus.Pending
            };
            await _verificationRepository.CreateAsync(verification);
            return Ok(new ApiResponse { Success = true, Message = "Background officer assigned" });
        }

        [HttpGet("feedback/questions")]
        public async Task<IActionResult> GetFeedbackQuestions()
        {
            var questions = await _feedbackQuestionRepository.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<FeedbackQuestion>> { Success = true, Data = questions });
        }

        [HttpPost("feedback/questions")]
        public async Task<IActionResult> AddFeedbackQuestion([FromBody] FeedbackQuestionViewModel model)
        {
            var question = new FeedbackQuestion 
            { 
                QuestionText = model.QuestionText,
                Order = model.Order,
                IsActive = model.IsActive
            };
            var created = await _feedbackQuestionRepository.CreateAsync(question);
            return Ok(new ApiResponse<FeedbackQuestion> { Success = true, Data = created });
        }

        [HttpPut("feedback/questions/{id}")]
        public async Task<IActionResult> UpdateFeedbackQuestion(int id, [FromBody] FeedbackQuestionViewModel model)
        {
            var question = await _feedbackQuestionRepository.GetByIdAsync(id);
            if (question == null) return NotFound(new ApiResponse { Success = false, Message = "Question not found" });
            question.QuestionText = model.QuestionText;
            question.Order = model.Order;
            question.IsActive = model.IsActive;
            await _feedbackQuestionRepository.UpdateAsync(question);
            return Ok(new ApiResponse { Success = true, Message = "Question updated" });
        }

        [HttpDelete("feedback/questions/{id}")]
        public async Task<IActionResult> DeleteFeedbackQuestion(int id)
        {
            var success = await _feedbackQuestionRepository.DeleteAsync(id);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "Question not found" });
            return Ok(new ApiResponse { Success = true, Message = "Question deleted" });
        }


[HttpGet("feedback")]
        public async Task<IActionResult> GetFeedback()
        {
            var feedback = await _feedbackRepository.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<Feedback>> { Success = true, Data = feedback });
        }

        [HttpGet("help")]
        public async Task<IActionResult> GetHelp()
        {
            var helps = await _helpRepository.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<Help>> { Success = true, Data = helps });
        }

        [HttpPost("help")]
        public async Task<IActionResult> AddHelp([FromBody] HelpViewModel model)
        {
            var help = new Help { Content = model.Content, Type = model.Type };
            var created = await _helpRepository.CreateAsync(help);
            return Ok(new ApiResponse<Help> { Success = true, Data = created });
        }

        [HttpPut("help/{id}")]
        public async Task<IActionResult> UpdateHelp(int id, [FromBody] HelpViewModel model)
        {
            var help = await _helpRepository.GetByIdAsync(id);
            if (help == null) return NotFound(new ApiResponse { Success = false, Message = "Help not found" });
            help.Content = model.Content;
            help.Type = model.Type;
            await _helpRepository.UpdateAsync(help);
            return Ok(new ApiResponse { Success = true, Message = "Help updated" });
        }

        [HttpDelete("help/{id}")]
        public async Task<IActionResult> DeleteHelp(int id)
        {
            var success = await _helpRepository.DeleteAsync(id);
            if (!success) return NotFound(new ApiResponse { Success = false, Message = "Help not found" });
            return Ok(new ApiResponse { Success = true, Message = "Help deleted" });
        }

        [HttpGet("loan-requests")]
        public async Task<IActionResult> GetLoanRequests([FromQuery] string? status = null)
        {
            var allLoans = await _loanRepository.GetAllAsync();
            IEnumerable<Loan> loans = allLoans;
            if (!string.IsNullOrEmpty(status))
            {
                loans = allLoans.Where(l => l.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase));
            }
            return Ok(new ApiResponse<IEnumerable<Loan>> { Success = true, Data = loans });
    }
}

    public class AssignOfficerViewModel
    {
        public int LoanId { get; set; }
        public int OfficerId { get; set; }
    }
}



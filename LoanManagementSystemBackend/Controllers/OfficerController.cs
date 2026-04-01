using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystemBackend.Repositories;
using LoanManagementSystemBackend.Models;
using System.Security.Claims;
using LoanManagementSystemBackend.ViewModels;

namespace LoanManagementSystemBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Officer")]
    public class OfficerController : ControllerBase
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IVerificationRepository _verificationRepository;

        public OfficerController(ILoanRepository loanRepository, IVerificationRepository verificationRepository)
        {
            _loanRepository = loanRepository;
            _verificationRepository = verificationRepository;
        }

[HttpGet("assigned-loans")]
        public async Task<IActionResult> GetAssignedLoans()
        {
            var officerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(officerIdClaim, out int officerId))
            {
                var loans = await _loanRepository.GetAssignedToOfficerAsync(officerId);
                return Ok(new ApiResponse<IEnumerable<Loan>> { Success = true, Data = loans });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var officerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(officerIdClaim, out int officerId))
            {
                var loans = await _loanRepository.GetAssignedToOfficerAsync(officerId);
                var totalLoans = loans.Count();
                var pendingLoans = loans.Count(l => l.Status.ToString() == "Pending" || l.Status.ToString() == "Assigned");
                var approvedLoans = loans.Count(l => l.Status.ToString() == "Approved");
                var rejectedLoans = loans.Count(l => l.Status.ToString() == "Rejected");

                var stats = new DashboardStatsViewModel
                {
                    TotalLoans = totalLoans,
                    PendingLoans = pendingLoans,
                    ApprovedLoans = approvedLoans,
                    RejectedLoans = rejectedLoans,
                    TotalUsers = 0
                };
                return Ok(new ApiResponse<DashboardStatsViewModel> { Success = true, Data = stats });
            }
            return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });
        }

        [HttpPut("verify-loan/{loanId}")]
        public async Task<IActionResult> VerifyLoan(int loanId, [FromBody] VerificationUpdateViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int officerId)) return Unauthorized(new ApiResponse { Success = false, Message = "Unauthorized" });

            var verification = new Verification 
            { 
                LoanId = loanId, 
                OfficerId = officerId, 
                Remarks = model.Remarks,
                Status = model.Status 
            };
            var created = await _verificationRepository.CreateAsync(verification);
            
            var loan = await _loanRepository.GetByIdAsync(loanId);
            if (loan != null)
            {
                loan.Status = model.Status;
                await _loanRepository.UpdateAsync(loan);
            }
            
            return Ok(new ApiResponse<Verification> { Success = true, Data = created });
        }

    }
}

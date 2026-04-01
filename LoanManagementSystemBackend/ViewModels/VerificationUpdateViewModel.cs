using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.ViewModels
{
    public class VerificationUpdateViewModel
    {
        public string Remarks { get; set; } = string.Empty;
        public LoanStatus Status { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public class Verification
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public int OfficerId { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string VerificationType { get; set; } = "Loan"; // "Background" or "Loan"
        public LoanStatus Status { get; set; } = LoanStatus.Pending; // Reuse LoanStatus

        public Loan Loan { get; set; } = null!;
        public User Officer { get; set; } = null!;
    }
}

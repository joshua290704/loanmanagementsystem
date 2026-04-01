using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public enum LoanStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Loan
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Pending;
        public int? AssignedOfficerId { get; set; }

        public User Customer { get; set; } = null!;
        public User? AssignedOfficer { get; set; }
    }
}

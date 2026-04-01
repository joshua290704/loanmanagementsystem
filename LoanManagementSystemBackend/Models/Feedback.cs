using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; } = string.Empty;

        public User User { get; set; } = null!;
    }
}

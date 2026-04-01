using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public class FeedbackQuestion
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int Order { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

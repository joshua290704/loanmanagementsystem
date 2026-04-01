using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public class Help
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = "general"; // admin, customer, officer
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

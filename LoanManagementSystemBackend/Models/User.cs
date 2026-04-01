using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystemBackend.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required, MinLength(2), RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain letters only")]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MinLength(6)]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "Customer";
public bool IsApproved { get; set; } = false;
        public bool IsEnabled { get; set; } = true;
    }
}

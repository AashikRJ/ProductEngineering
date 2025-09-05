using System;
using System.ComponentModel.DataAnnotations;

namespace YourProjectNamespace.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [RegularExpression(@"^[^@\s]+@zfinance\.com$", ErrorMessage = "Email must end with @zfinance.com")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        public string FullName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}

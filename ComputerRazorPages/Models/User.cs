using System;
using System.ComponentModel.DataAnnotations;

namespace ComputerRazorPages.Models
{
    public class User
    {
        public int Id { get; set; }

        [Display(Name = "Họ và tên")]
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // L?u hash m?t kh?u (không l?u m?t kh?u thô)
        [Display(Name = "Mật khẩu (hash)")]
        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Display(Name = "Vai trò")]
        [StringLength(20)]
        public string Role { get; set; } = "User";

        [Display(Name = "Thời gian tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

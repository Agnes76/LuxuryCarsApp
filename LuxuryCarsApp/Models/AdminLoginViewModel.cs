using System.ComponentModel.DataAnnotations;

namespace LuxuryCarsApp.Models
{
    public class AdminLoginViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = "admin@luxuryauto.com";

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
    }  

    public class LoginResponse
    {
        public string Email { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace TableTap.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Enter your password.")]
        public string Password { get; set; } = "";
    }
}

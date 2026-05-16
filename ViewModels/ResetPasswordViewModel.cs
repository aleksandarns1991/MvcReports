using System.ComponentModel.DataAnnotations;

namespace MvcReports.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "E-mail address is required.")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Confirmation is required.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),ErrorMessage = "Passwords must match!")]
        public string? ConfirmPassword { get; set; }
        
        public string? Token { get; set; }
    }
}

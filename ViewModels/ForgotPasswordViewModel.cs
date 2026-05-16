using System.ComponentModel.DataAnnotations;

namespace MvcReports.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-mail address is required.")]
        [EmailAddress]
        public string? Email { get; set; }
    }
}

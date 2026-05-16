using System.ComponentModel.DataAnnotations;

namespace MvcReports.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Licence ID is required.")]
        [Range(1, 99999, ErrorMessage = "Licence ID must be in range from 1 - 99999.")]
        public int LicenceID { get; set; }

        [Required(ErrorMessage = "E-mail address is required.")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Password confirmation is required.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords must match!")]
        public string? ConfirmedPassword { get; set; }
    }
}
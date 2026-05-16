using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MvcReports.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "First name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Licence ID is required.")]
        [Range(1, 99999, ErrorMessage = "Licence ID must be in range 1 - 99999")]
        public int LicenceID { get; set; }
    }
}

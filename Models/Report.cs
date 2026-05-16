using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcReports.Models
{
    public class Report
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required(ErrorMessage = "Title is required.")]        
        public string? Title { get; set; }      
        
        [Required(ErrorMessage = "Store number is required.")]
        public string? StoreNumber { get; set; }

        [Required(ErrorMessage = "Creation date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime? CreatedAt { get; set; }

        [Required]
        [StringLength(999,ErrorMessage = "Description must contain total of 999 characters.")]
        public string? Description { get; set; }

        public string? UserID { get; set; }
        public bool IsReported { get; set; }
        public bool IsPaid { get; set; }

        public Report(string? userID)
        {
            UserID = userID;
        }

        public Report()
        { 
        }
    }
}
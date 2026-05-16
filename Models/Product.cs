using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcReports.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int ReportID { get; set; }

        public int ProductID { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string? Title { get; set; }
        
        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1,99,ErrorMessage = "Quantity must be in range from 1 - 99")]
        public int Quantity { get; set; }
        
        [Required(ErrorMessage = "Price is required.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public Product(int reportID)
        {
            ReportID = reportID;    
        }

        public Product()
        { 
        }
    }
}
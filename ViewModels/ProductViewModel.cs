using MvcReports.Models;

namespace MvcReports.ViewModels
{
    public class ProductViewModel
    {
        public int ReportID { get; set; }
        public IEnumerable<Product> Products { get; set; }
        public decimal Total { get; set; }
        public int Count { get; set; }

        public ProductViewModel(IEnumerable<Product> products)
        {
            Products = products ?? Enumerable.Empty<Product>();
            Total = Products.Sum(p => p.Price * p.Quantity);
            Count = Products.Count();
        }
    }
}
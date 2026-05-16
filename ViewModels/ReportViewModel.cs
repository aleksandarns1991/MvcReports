using MvcReports.Models;

namespace MvcReports.ViewModels
{
    public class ReportViewModel
    {
        public List<Report> Reports { get; set; }
        public Month? CurrentMonth { get; set; }

        public ReportViewModel(List<Report> reports)
        {
            Reports = reports;
        }
    }
}

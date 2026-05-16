namespace MvcReports.ViewModels
{
    public class EmailErrorViewModel
    {
        public string? ErrorMessage { get; set; }

        public EmailErrorViewModel(string? errorMessage)
        {
            ErrorMessage = errorMessage;
        }
    }
}

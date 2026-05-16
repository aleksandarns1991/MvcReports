namespace MvcReports.Services
{
    public interface IEmailService
    {
        string? ErrorMessage { get; set; }
        Task<bool> SendMailAsync(string? to,string? subject, string? content);
    }
}

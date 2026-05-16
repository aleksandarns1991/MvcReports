using System.Net;
using System.Net.Mail;

namespace MvcReports.Services
{
    public class EmailService : IEmailService
    {
        public string? ErrorMessage { get; set; }

        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> SendMailAsync(string? to, string? subject, string? content)
        {
            try
            {
                var host = _config["EmailSettings:Hostname"];
                var port = int.Parse(_config["EmailSettings:Port"]!);

                var user = _config["EmailSettings:Username"];
                var pass = _config["EmailSettings:Password"];

                var client = new SmtpClient(host,port)
                {
                    UseDefaultCredentials = false,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(user,pass)
                };

                var sender = _config["EmailSettings:Sender"]!;

                var message = new MailMessage
                {
                    From = new MailAddress(sender),
                    Subject = subject,
                    Body = content,
                    IsBodyHtml = true
                };

                message.To.Add(to!);

                await client.SendMailAsync(message);

                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return false;
            }
        }
    }
}

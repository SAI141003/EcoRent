using System.Net;
using System.Net.Mail;

namespace EcoRent.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("EmailSettings");

            var smtpServer = smtpSettings["SmtpServer"] ?? throw new InvalidOperationException("SmtpServer not configured");
            var smtpPortStr = smtpSettings["SmtpPort"] ?? throw new InvalidOperationException("SmtpPort not configured");
            var smtpUsername = smtpSettings["SmtpUsername"] ?? throw new InvalidOperationException("SmtpUsername not configured");
            var smtpPassword = smtpSettings["SmtpPassword"] ?? throw new InvalidOperationException("SmtpPassword not configured");
            var fromEmail = smtpSettings["FromEmail"] ?? throw new InvalidOperationException("FromEmail not configured");
            var fromName = smtpSettings["FromName"] ?? "EcoRent";

            using var client = new SmtpClient(smtpServer)
            {
                Port = int.Parse(smtpPortStr),
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}

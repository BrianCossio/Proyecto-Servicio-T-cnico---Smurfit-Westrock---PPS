using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(List<string> recipients, string subject, string body);
        Task SendEmailAsync(string recipient, string subject, string body);//para enviar mail a un solo destinatario
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(List<string> recipients, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");
            bool isEnabled = bool.Parse(smtpSettings["IsEnabled"] ?? "true");

            if (!isEnabled)
            {
                return; // No envía correos si está deshabilitado en el appsettings
            }
            var smtpClient = new SmtpClient
            {
                Host = smtpSettings["Server"],
                Port = int.Parse(smtpSettings["Port"]),
                EnableSsl = bool.Parse(smtpSettings["EnableSsl"]),
                Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"])
            };

            using var message = new MailMessage
            {
                From = new MailAddress(smtpSettings["SenderEmail"], smtpSettings["SenderName"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            foreach (var recipient in recipients.Where(r => !string.IsNullOrWhiteSpace(r)))
            {
                message.To.Add(recipient);
            }

            if (message.To.Count > 0)
            {
                await smtpClient.SendMailAsync(message);
            }
        }

        public async Task SendEmailAsync(string recipient, string subject, string body)
        {
            // Reutiliza la lógica existente pasando una lista con un solo destinatario
            await SendEmailAsync(new List<string> { recipient }, subject, body);
        }
    }
}
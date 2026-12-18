using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config) => _config = config;

        public async Task SendAsync(string to, string subject, string body)
        {
            var host = _config["Smtp:Host"];
            if (string.IsNullOrEmpty(host)) return;

            using var client = new SmtpClient(host, int.Parse(_config["Smtp:Port"] ?? "587"))
            {
                Credentials = new NetworkCredential(_config["Smtp:User"], _config["Smtp:Password"]),
                EnableSsl = bool.Parse(_config["Smtp:EnableSsl"] ?? "true")
            };

            var message = new MailMessage
            {
                From = new MailAddress(_config["Smtp:From"] ?? _config["Smtp:User"]!),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };
            message.To.Add(to);

            await client.SendMailAsync(message);
        }
    }
}
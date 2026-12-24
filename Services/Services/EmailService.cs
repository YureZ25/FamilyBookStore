using Microsoft.Extensions.Options;
using Services.Services.Contracts;
using System.Net;
using System.Net.Mail;

namespace Services.Services
{
    internal class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task Send(string to, string subject, string text, CancellationToken cancellationToken)
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
            };

            using var message = new MailMessage(new MailAddress(_settings.Username, "Family Book Store"), new MailAddress(to))
            {
                Subject = subject,
                Body = text,
            };

            await client.SendMailAsync(message, cancellationToken);
        }
    }
}

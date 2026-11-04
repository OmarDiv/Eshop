using Microsoft.AspNetCore.Identity.UI.Services;

namespace Eshop.Auth.Services
{
    /// <summary>
    /// Development-only email sender that logs emails to the console instead of sending them.
    /// Replace with a real email service (SendGrid, SMTP, etc.) for production.
    /// </summary>
    public class DevEmailSender : IEmailSender
    {
        private readonly ILogger<DevEmailSender> _logger;

        public DevEmailSender(ILogger<DevEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation("📧 Email to: {Email}, Subject: {Subject}, Body: {Body}", email, subject, htmlMessage);
            return Task.CompletedTask;
        }
    }
}

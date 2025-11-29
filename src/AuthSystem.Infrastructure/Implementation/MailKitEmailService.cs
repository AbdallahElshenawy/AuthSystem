using AuthSystem.Application.Interfaces;
using AuthSystem.Infrastructure.Helpers;
using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AuthSystem.Infrastructure.Implementation
{
    public class MailKitEmailService(IOptions<EmailSettings> emailOptions, ILogger<MailKitEmailService> logger) : IEmailService
    {
        private readonly EmailSettings _emailSettings = emailOptions.Value;

        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false)
        {
            // 1. Create the MimeMessage
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder();

            // Set content type based on the isHtml flag
            if (isHtml)
            {
                bodyBuilder.HtmlBody = body;
            }
            else
            {
                bodyBuilder.TextBody = body;
            }
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.Password);

                await client.SendAsync(message);

                logger.LogInformation("Email sent successfully to {ToEmail}.", toEmail);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send email to {ToEmail} via SMTP. Check configuration.", toEmail);
                throw new ApplicationException($"Email sending failed: Could not connect to SMTP server or authenticate.");
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
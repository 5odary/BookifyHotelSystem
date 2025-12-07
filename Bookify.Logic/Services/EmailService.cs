using Bookify.Logic.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace Bookify.Logic.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendBookingConfirmationAsync(string toEmail, string userName, int bookingId, decimal totalAmount, DateTime checkIn, DateTime checkOut)
        {
            var subject = "Booking Confirmation - Bookify Hotel";
            var body = $@"
                <html>
                <body>
                    <h2>Booking Confirmation</h2>
                    <p>Dear {userName},</p>
                    <p>Your booking has been confirmed!</p>
                    <p><strong>Booking ID:</strong> {bookingId}</p>
                    <p><strong>Check-in:</strong> {checkIn:yyyy-MM-dd}</p>
                    <p><strong>Check-out:</strong> {checkOut:yyyy-MM-dd}</p>
                    <p><strong>Total Amount:</strong> ${totalAmount:F2}</p>
                    <p>Thank you for choosing Bookify Hotel!</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPaymentInvoiceAsync(string toEmail, string userName, int paymentId, decimal amount, string paymentMethod)
        {
            var subject = "Payment Invoice - Bookify Hotel";
            var body = $@"
                <html>
                <body>
                    <h2>Payment Invoice</h2>
                    <p>Dear {userName},</p>
                    <p>Your payment has been processed successfully.</p>
                    <p><strong>Payment ID:</strong> {paymentId}</p>
                    <p><strong>Amount:</strong> ${amount:F2}</p>
                    <p><strong>Payment Method:</strong> {paymentMethod}</p>
                    <p>Thank you for your payment!</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpServer = _configuration["Email:SmtpServer"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["Email:Username"];
                var smtpPassword = _configuration["Email:Password"];
                var fromEmail = _configuration["Email:FromEmail"] ?? "noreply@bookify.com";
                var fromName = _configuration["Email:FromName"] ?? "Bookify Hotel";

                // If email is not configured, log and return (for development)
                if (string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
                {
                    _logger.LogWarning("Email not configured. Email would be sent to: {Email}, Subject: {Subject}", toEmail, subject);
                    return;
                }

                using var client = new SmtpClient(smtpServer, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                using var message = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                message.To.Add(toEmail);

                await client.SendMailAsync(message);
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                // Don't throw - email failure shouldn't break the application
            }
        }
    }
}


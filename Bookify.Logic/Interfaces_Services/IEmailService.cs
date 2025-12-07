namespace Bookify.Logic.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(string toEmail, string userName, int bookingId, decimal totalAmount, DateTime checkIn, DateTime checkOut);
        Task SendPaymentInvoiceAsync(string toEmail, string userName, int paymentId, decimal amount, string paymentMethod);
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}


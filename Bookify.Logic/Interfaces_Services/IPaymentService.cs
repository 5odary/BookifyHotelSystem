using Bookify.Core.Entities;

namespace Bookify.Logic.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreateStripeSessionAsync(decimal amount, string description);
        Task<Payment> SavePaymentAsync(int bookingId, decimal amount, string sessionId);

        Task<bool> ConfirmPaymentAsync(string sessionId);
        Task<bool> MarkPaymentFailedAsync(string sessionId);
    }
}

using Bookify.Core.Configs;
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Bookify.Logic.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly StripeSettings _settings;

        public PaymentService(IUnitOfWork uow, IOptions<StripeSettings> settings)
        {
            _uow = uow;
            _settings = settings.Value;

            StripeConfiguration.ApiKey = _settings.SecretKey;
        }

        // ============================================================
        // 1) Create Stripe Session
        // ============================================================
        public async Task<string> CreateStripeSessionAsync(decimal amount, string description)
        {
            var options = new SessionCreateOptions
            {
                Mode = "payment",
                PaymentMethodTypes = new List<string> { "card" },

                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            UnitAmountDecimal = amount * 100,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = description
                            }
                        }
                    }
                },

                SuccessUrl = _settings.SuccessUrl,
                CancelUrl = _settings.CancelUrl
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return session.Id;
        }

        // ============================================================
        // 2) Save Payment
        // ============================================================
        public async Task<Payment> SavePaymentAsync(int bookingId, decimal amount, string sessionId)
        {
            var payment = new Payment
            {
                BookingId = bookingId,
                Amount = amount,
                StripeId = sessionId,
                Status = "Pending",
                Date = DateTime.Now
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            return payment;
        }

        // ============================================================
        // 3) Confirm Payment (Webhook)
        // ============================================================
        public async Task<bool> ConfirmPaymentAsync(string sessionId)
        {
            var payment = await _uow.Payments
                .Query()
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.StripeId == sessionId);

            if (payment == null)
                return false;

            payment.Status = "Paid";
            _uow.Payments.Update(payment);

            // Update Booking
            payment.Booking.Status = "Confirmed";
            _uow.Bookings.Update(payment.Booking);

            await _uow.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // 4) Mark Payment Failed (Webhook)
        // ============================================================
        public async Task<bool> MarkPaymentFailedAsync(string sessionId)
        {
            var payment = await _uow.Payments
                .Query()
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.StripeId == sessionId);

            if (payment == null)
                return false;

            payment.Status = "Failed";
            _uow.Payments.Update(payment);

            // Booking → Cancelled
            payment.Booking.Status = "Cancelled";
            _uow.Bookings.Update(payment.Booking);

            // Re-open room
            var room = await _uow.Rooms.GetByIdAsync(payment.Booking.RoomId);
            if (room != null)
            {
                room.IsAvailable = true;
                _uow.Rooms.Update(room);
            }

            await _uow.SaveChangesAsync();
            return true;
        }
    }
}

namespace Bookify.Core.DTOs.Payment
{
    public class CreateStripeSessionDto
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
    }
}


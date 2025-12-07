namespace Bookify.Core.DTOs.Payment
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string StripeId { get; set; } 
        public string Status { get; set; }   
        public DateTime Date { get; set; }
    }
}

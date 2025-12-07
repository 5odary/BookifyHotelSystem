using Bookify.Core.DTOs.Payment;
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Bookify.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IUnitOfWork _uow;

        public PaymentController(IPaymentService paymentService, IUnitOfWork uow)
        {
            _paymentService = paymentService;
            _uow = uow;
        }

 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllPayments()
        {
            var payments = await _uow.Payments.Query()
                .Include(p => p.Booking)
                .ToListAsync();

            var paymentDtos = payments.Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                BookingId = p.BookingId,
                Amount = p.Amount,
                StripeId = p.StripeId,
                Status = p.Status,
                Date = p.Date
            }).ToList();

            return Ok(paymentDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPaymentById(int id)
        {
            var payment = await _uow.Payments.Query()
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound(new { Message = "Payment not found" });

            var paymentDto = new PaymentDto
            {
                PaymentId = payment.PaymentId,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                StripeId = payment.StripeId,
                Status = payment.Status,
                Date = payment.Date
            };

            return Ok(paymentDto);
        }

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> CreatePayment([FromBody] CreatePaymentDto dto)
        {
            if (dto.Amount <= 0)
                return BadRequest(new { Message = "Amount must be greater than 0" });

            var booking = await _uow.Bookings.GetByIdAsync(dto.BookingId);
            if (booking == null)
                return BadRequest(new { Message = "Invalid BookingId" });

            var payment = await _paymentService.SavePaymentAsync(dto.BookingId, dto.Amount, null);

            var paymentDto = new PaymentDto
            {
                PaymentId = payment.PaymentId,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                Status = payment.Status,
                StripeId = payment.StripeId,
                Date = payment.Date
            };

            return CreatedAtAction(nameof(GetPaymentById), new { id = payment.PaymentId }, paymentDto);
        }

        [HttpPost("create-session")]
        public async Task<ActionResult<object>> CreateStripeSession([FromBody] CreatePaymentDto dto)
        {
            if (dto.Amount <= 0)
                return BadRequest(new { Message = "Amount must be greater than 0" });

            if (dto.BookingId <= 0)
                return BadRequest(new { Message = "Invalid BookingId" });

            var booking = await _uow.Bookings.GetByIdAsync(dto.BookingId);
            if (booking == null)
                return BadRequest(new { Message = "Booking not found" });

            try
            {
                var description = $"Booking #{dto.BookingId} - Hotel Reservation";
                var sessionId = await _paymentService.CreateStripeSessionAsync(dto.Amount, description);

                // Save payment with session ID
                var payment = await _paymentService.SavePaymentAsync(dto.BookingId, dto.Amount, sessionId);

                return Ok(new
                {
                    SessionId = sessionId,
                    PaymentId = payment.PaymentId,
                    Message = "Stripe session created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Failed to create Stripe session: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _uow.Payments.GetByIdAsync(id);
            if (payment == null)
                return NotFound(new { Message = "Payment not found" });

            _uow.Payments.Remove(payment);
            await _uow.SaveChangesAsync();
            return NoContent();
        }
    }
}

using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using System.IO;
using System.Threading.Tasks;

namespace Bookify.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly string _stripeEndpointSecret;

        public WebhookController(IUnitOfWork uow, IConfiguration config)
        {
            _uow = uow;
            _stripeEndpointSecret = config["Stripe:WebhookSecret"];
        }

        [HttpPost("stripe")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _stripeEndpointSecret
                );

                if (stripeEvent.Type == "checkout.session.completed")
                {
                    var session = stripeEvent.Data.Object as Session;
                    if (session != null)
                    {
                        var bookingIdStr = session.Metadata["BookingId"];
                        if (int.TryParse(bookingIdStr, out int bookingId))
                        {
                            var booking = await _uow.Bookings.GetByIdAsync(bookingId);
                            if (booking != null)
                            {
                                var payment = new Payment
                                {
                                    BookingId = booking.BookingId,
                                    Amount = (decimal)(session.AmountTotal / 100m),
                                    StripeId = session.Id,
                                    Status = "Paid",
                                    Date = DateTime.UtcNow
                                };

                                await _uow.Payments.AddAsync(payment);

                                booking.Status = "Confirmed";
                                _uow.Bookings.Update(booking);

                                await _uow.SaveChangesAsync();
                            }
                        }
                    }
                }

                return Ok();
            }
            catch (StripeException e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
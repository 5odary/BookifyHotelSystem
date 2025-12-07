using Bookify.Core.DTOs.Booking;
using Bookify.Logic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookify.PL.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IPaymentService _paymentService;
        private readonly IEmailService _emailService;
        private readonly UserManager<Bookify.Core.Entities.ApplicationUser> _userManager;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            IBookingService bookingService,
            IRoomService roomService,
            IPaymentService paymentService,
            IEmailService emailService,
            UserManager<Bookify.Core.Entities.ApplicationUser> userManager,
            ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _paymentService = paymentService;
            _emailService = emailService;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int roomId, DateTime? checkIn, DateTime? checkOut)
        {
            var room = await _roomService.GetRoomByIdAsync(roomId);
            if (room == null)
            {
                return NotFound();
            }

            ViewBag.Room = room;
            ViewBag.CheckIn = checkIn ?? DateTime.Today.AddDays(1);
            ViewBag.CheckOut = checkOut ?? DateTime.Today.AddDays(2);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            if (!ModelState.IsValid)
            {
                var room = await _roomService.GetRoomByIdAsync(dto.RoomId);
                ViewBag.Room = room;
                return View(dto);
            }

            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var booking = await _bookingService.CreateBookingAsync(
                    userId,
                    dto.RoomId,
                    dto.CheckIn,
                    dto.CheckOut);

                // Send confirmation email
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                {
                    await _emailService.SendBookingConfirmationAsync(
                        user.Email,
                        $"{user.FirstName} {user.LastName}",
                        booking.BookingId,
                        booking.TotalAmount,
                        booking.CheckInDate,
                        booking.CheckOutDate);
                }

                TempData["SuccessMessage"] = "Booking created successfully!";
                return RedirectToAction("Details", new { id = booking.BookingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                ModelState.AddModelError("", ex.Message);
                var room = await _roomService.GetRoomByIdAsync(dto.RoomId);
                ViewBag.Room = room;
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var booking = await _bookingService.GetBookingDetailsAsync(id);

                if (booking == null || booking.UserId != userId)
                {
                    return NotFound();
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading booking details");
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var bookings = await _bookingService.GetBookingsForUserAsync(userId);
                return View(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user bookings");
                return View(new List<Bookify.Core.Entities.Booking>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var booking = await _bookingService.GetBookingDetailsAsync(id);

                if (booking == null || booking.UserId != userId)
                {
                    return NotFound();
                }

                var result = await _bookingService.CancelBookingAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Booking cancelled successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to cancel booking.";
                }

                return RedirectToAction("MyBookings");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling booking");
                TempData["ErrorMessage"] = "An error occurred while cancelling the booking.";
                return RedirectToAction("MyBookings");
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Cart()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int bookingId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var booking = await _bookingService.GetBookingDetailsAsync(bookingId);

                if (booking == null || booking.UserId != userId)
                {
                    return NotFound();
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading checkout");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int bookingId, string paymentMethod)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var booking = await _bookingService.GetBookingDetailsAsync(bookingId);

                if (booking == null || booking.UserId != userId)
                {
                    return NotFound();
                }

                if (paymentMethod == "Stripe")
                {
                    // Create Stripe session
                    var sessionId = await _paymentService.CreateStripeSessionAsync(
                        booking.TotalAmount,
                        $"Booking #{booking.BookingId}");

                    await _paymentService.SavePaymentAsync(bookingId, booking.TotalAmount, sessionId);

                    // Redirect to Stripe checkout
                    var stripePublishableKey = HttpContext.RequestServices
                        .GetRequiredService<IConfiguration>()["Stripe:PublishableKey"];

                    ViewBag.StripeSessionId = sessionId;
                    ViewBag.StripePublishableKey = stripePublishableKey;
                    return View("StripeCheckout", booking);
                }
                else if (paymentMethod == "PayAtHotel" || paymentMethod == "Cash")
                {
                    // Local payment - mark as pending
                    var payment = await _paymentService.SavePaymentAsync(bookingId, booking.TotalAmount, "LOCAL");
                    payment.Status = "Pending";
                    // Update payment status would be handled by service

                    var user = await _userManager.FindByIdAsync(userId.ToString());
                    if (user != null)
                    {
                        await _emailService.SendPaymentInvoiceAsync(
                            user.Email,
                            $"{user.FirstName} {user.LastName}",
                            payment.PaymentId,
                            payment.Amount,
                            paymentMethod);
                    }

                    TempData["SuccessMessage"] = "Payment will be processed at the hotel.";
                    return RedirectToAction("Details", new { id = bookingId });
                }

                ModelState.AddModelError("", "Invalid payment method.");
                return View("Checkout", booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment");
                TempData["ErrorMessage"] = "An error occurred while processing payment.";
                return RedirectToAction("Checkout", new { bookingId });
            }
        }
    }
}

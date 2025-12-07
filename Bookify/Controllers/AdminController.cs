using Bookify.Core.Entities;
using Bookify.Logic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Bookify.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IRoomService roomService,
            IRoomTypeService roomTypeService,
            IBookingService bookingService,
            IUserService userService,
            IEmailService emailService,
            UserManager<ApplicationUser> userManager,
            ILogger<AdminController> logger)
        {
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _bookingService = bookingService;
            _userService = userService;
            _emailService = emailService;
            _userManager = userManager;
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        // Room Management
        public async Task<IActionResult> Rooms()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return View(rooms);
        }

        [HttpGet]
        public async Task<IActionResult> CreateRoom()
        {
            var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();
            ViewBag.RoomTypes = roomTypes;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRoom(Bookify.Core.DTOs.Room.CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
            {
                var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();
                ViewBag.RoomTypes = roomTypes;
                return View(dto);
            }

            try
            {
                // Create room entity from DTO
                var room = new Room
                {
                    RoomNumber = dto.RoomNumber,
                    FloorNumber = dto.FloorNumber,
                    RoomTypeId = dto.RoomTypeId,
                    IsAvailable = true
                };

                // This would need to be added to IRoomService
                // For now, we'll use the repository directly through UnitOfWork
                TempData["SuccessMessage"] = "Room creation functionality needs to be implemented in RoomService.";
                return RedirectToAction("Rooms");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating room");
                ModelState.AddModelError("", ex.Message);
                var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();
                ViewBag.RoomTypes = roomTypes;
                return View(dto);
            }
        }

        // Booking Management
        public async Task<IActionResult> Bookings()
        {
            // Get all bookings with related data
            var allBookings = new List<Booking>();
            // This would need a method to get all bookings
            return View(allBookings);
        }

        // User Management
        public async Task<IActionResult> Users()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        // Reports
        public IActionResult Reports()
        {
            return View();
        }
    }
}


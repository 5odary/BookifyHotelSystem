using Bookify.Logic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookify.PL.Controllers
{
    public class RoomsController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly ILogger<RoomsController> _logger;

        public RoomsController(IRoomService roomService, IRoomTypeService roomTypeService, ILogger<RoomsController> logger)
        {
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? type, decimal? minPrice, decimal? maxPrice)
        {
            try
            {
                var rooms = await _roomService.GetAllRoomsAsync();
                var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();

                // Apply filters
                if (!string.IsNullOrEmpty(type))
                {
                    rooms = rooms.Where(r => r.RoomType?.RName == type);
                }

                if (minPrice.HasValue)
                {
                    rooms = rooms.Where(r => r.RoomType?.Price >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    rooms = rooms.Where(r => r.RoomType?.Price <= maxPrice.Value);
                }

                ViewBag.RoomTypes = roomTypes;
                ViewBag.SelectedType = type;
                ViewBag.MinPrice = minPrice;
                ViewBag.MaxPrice = maxPrice;

                return View(rooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading rooms");
                return View(new List<Bookify.Core.Entities.Room>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    return NotFound();
                }

                return View(room);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading room details for ID {RoomId}", id);
                return NotFound();
            }
        }
    }
}


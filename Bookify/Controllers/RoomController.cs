using Bookify.Core.DTOs.Room;
using Bookify.Core.Entities;
using Bookify.Data;
using Microsoft.AspNetCore.Mvc;


namespace Bookify.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public ActionResult<IEnumerable<RoomDto>> GetAllRooms()
        {
            var rooms = _context.Rooms.Select(r => new RoomDto
            {
                RoomId = r.RoomId,
                RoomNumber = r.RoomNumber,
                FloorNumber = r.FloorNumber,
                IsAvailable = r.IsAvailable,
                RoomTypeId = r.RoomTypeId
            }).ToList();

            return Ok(rooms);
        }


        [HttpGet("{id}")]
        public ActionResult<RoomDto> GetRoomById(int id)
        {
            var room = _context.Rooms.Where(r => r.RoomId == id)
                .Select(r => new RoomDto
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    FloorNumber = r.FloorNumber,
                    IsAvailable = r.IsAvailable,
                    RoomTypeId = r.RoomTypeId
                }).FirstOrDefault();

            if (room == null)
                return NotFound(new { Message = "Room not found" });

            return Ok(room);
        }

      
        [HttpPost]
        public ActionResult<RoomDto> CreateRoom([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // تحقق من وجود RoomType
            var roomType = _context.RoomTypes.Find(dto.RoomTypeId);
            if (roomType == null)
                return BadRequest(new { Message = "Invalid RoomTypeId" });

            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                FloorNumber = dto.FloorNumber,
                RoomTypeId = dto.RoomTypeId,
                IsAvailable = true
            };

            _context.Rooms.Add(room);
            _context.SaveChanges();

            var roomDto = new RoomDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                FloorNumber = room.FloorNumber,
                IsAvailable = room.IsAvailable,
                RoomTypeId = room.RoomTypeId
            };

            return CreatedAtAction(nameof(GetRoomById), new { id = room.RoomId }, roomDto);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateRoom(int id, [FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var room = _context.Rooms.Find(id);
            if (room == null)
                return NotFound(new { Message = "Room not found" });

            var roomType = _context.RoomTypes.Find(dto.RoomTypeId);
            if (roomType == null)
                return BadRequest(new { Message = "Invalid RoomTypeId" });

            room.RoomNumber = dto.RoomNumber;
            room.FloorNumber = dto.FloorNumber;
            room.RoomTypeId = dto.RoomTypeId;

            _context.SaveChanges();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteRoom(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room == null)
                return NotFound(new { Message = "Room not found" });

            var hasBookings = _context.Bookings.Any(b => b.RoomId == id);
            if (hasBookings)
                return BadRequest(new { Message = "Cannot delete room with existing bookings" });

            _context.Rooms.Remove(room);
            _context.SaveChanges();
            return NoContent();
        }
    }
}

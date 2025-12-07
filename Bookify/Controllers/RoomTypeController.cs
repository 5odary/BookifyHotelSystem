using Bookify.Core.DTOs.RoomType;
using Bookify.Core.DTOs;
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookify.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypeController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public RoomTypeController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _uow.RoomTypes.GetAllAsync();

            var mapped = types.Select(t => new RoomTypeDto
            {
                RoomTypeId = t.RoomTypeId,
                RName = t.RName,
                Description = t.Description,
                Price = t.Price
            });

            return Ok(mapped);
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var type = await _uow.RoomTypes.GetByIdAsync(id);

            if (type == null)
                return NotFound("Room type not found.");

            var dto = new RoomTypeDto
            {
                RoomTypeId = type.RoomTypeId,
                RName = type.RName,
                Description = type.Description,
                Price = type.Price
            };

            return Ok(dto);
        }



        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateRoomTypeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newType = new RoomType
            {
                RName = dto.RName,
                Description = dto.Description,
                Price = dto.Price
            };

            await _uow.RoomTypes.AddAsync(newType);
            await _uow.SaveChangesAsync();

            return Ok(new
            {
                Message = "Room type created successfully",
                RoomType = newType
            });
        }

    
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, CreateRoomTypeDto dto)
        {
            var existing = await _uow.RoomTypes.GetByIdAsync(id);

            if (existing == null)
                return NotFound("Room type not found.");

            existing.RName = dto.RName;
            existing.Description = dto.Description;
            existing.Price = dto.Price;

            _uow.RoomTypes.Update(existing);
            await _uow.SaveChangesAsync();

            return Ok(new
            {
                Message = "Room type updated successfully",
                RoomType = existing
            });
        }



        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var type = await _uow.RoomTypes.GetByIdAsync(id);

            if (type == null)
                return NotFound("Room type not found.");

            _uow.RoomTypes.Remove(type);
            await _uow.SaveChangesAsync();

            return Ok(new { Message = "Deleted successfully" });
        }
    }
}

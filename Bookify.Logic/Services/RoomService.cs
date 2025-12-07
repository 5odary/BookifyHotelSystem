using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Logic.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _uow;

        public RoomService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync()
        {
            return await _uow.Rooms.Query()
                .Where(r => r.IsAvailable)
                .Include(r => r.RoomType)
                .ToListAsync();
        }

        public async Task<Room> GetRoomByIdAsync(int roomId)
        {
            return await _uow.Rooms
                .Query()
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _uow.Rooms.Query()
                .Include(r => r.RoomType)
                .ToListAsync();
        }

        public async Task<bool> MarkRoomAsAvailableAsync(int roomId)
        {
            var room = await _uow.Rooms.GetByIdAsync(roomId);
            if (room == null) return false;

            room.IsAvailable = true;
            _uow.Rooms.Update(room);

            await _uow.SaveChangesAsync();
            return true;
        }
    }
}

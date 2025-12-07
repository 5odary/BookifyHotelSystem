using Bookify.Core.Entities;

namespace Bookify.Logic.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAvailableRoomsAsync();
        Task<Room> GetRoomByIdAsync(int roomId);
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<bool> MarkRoomAsAvailableAsync(int roomId);
    }
}



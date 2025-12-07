using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;

namespace Bookify.Logic.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IUnitOfWork _uow;

        public RoomTypeService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<RoomType>> GetAllRoomTypesAsync()
        {
            return await _uow.RoomTypes.GetAllAsync();
        }

        public async Task<RoomType> GetRoomTypeByIdAsync(int id)
        {
            return await _uow.RoomTypes.GetByIdAsync(id);
        }

        public async Task AddRoomTypeAsync(RoomType roomType)
        {
            await _uow.RoomTypes.AddAsync(roomType);
            await _uow.SaveChangesAsync();
        }

        public async Task UpdateRoomTypeAsync(RoomType roomType)
        {
            _uow.RoomTypes.Update(roomType);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteRoomTypeAsync(int id)
        {
            var rt = await _uow.RoomTypes.GetByIdAsync(id);
            if (rt != null)
            {
                _uow.RoomTypes.Remove(rt);
                await _uow.SaveChangesAsync();
            }
        }
    }
}

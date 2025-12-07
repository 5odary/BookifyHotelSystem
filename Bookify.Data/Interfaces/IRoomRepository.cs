  using Bookify.Core.Entities;

    namespace Bookify.Data.Interfaces
    {
        public interface IRoomRepository : IGenericRepository<Room>
        {
            Task<IEnumerable<Room>> GetAvailableRoomsAsync();
        }
    }



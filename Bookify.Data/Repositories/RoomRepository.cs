
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Data.Repositories
{
    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync()
        {
            return await _dbSet.Where(r => r.IsAvailable)
                .Include(r => r.RoomType)
                .ToListAsync();
        }
    }
}

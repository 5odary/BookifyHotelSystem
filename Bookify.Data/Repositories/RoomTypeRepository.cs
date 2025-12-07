

using Bookify.Core.Entities;
using Bookify.Data.Interfaces;

namespace Bookify.Data.Repositories
{
    public class RoomTypeRepository : GenericRepository<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(AppDbContext context) : base(context)
        {
        }
    }
}


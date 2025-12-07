
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Data.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId)
        {
            return await _dbSet
                .Where(b => b.UserId == userId)
                .Include(b => b.Room)
                .ToListAsync();
        }

        public async Task<Booking> GetBookingDetailsAsync(int bookingId)
        {
            return await _dbSet
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }
    }
}
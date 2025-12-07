using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Bookify.Core.Entities;

namespace Bookify.Data.Interfaces
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId);
        Task<Booking> GetBookingDetailsAsync(int bookingId);
      

    }
}


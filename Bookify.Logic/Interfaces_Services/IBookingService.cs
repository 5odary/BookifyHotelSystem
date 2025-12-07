using Bookify.Core.Entities;

namespace Bookify.Logic.Interfaces
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(int userId, int roomId, DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId);
        Task<Booking> GetBookingDetailsAsync(int bookingId);
        Task<bool> CancelBookingAsync(int bookingId);
        Task<bool> IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut);
        decimal CalculatePrice(decimal pricePerNight, DateTime checkIn, DateTime checkOut);
        Task AutoCancelUnpaidBookings();
    }
}

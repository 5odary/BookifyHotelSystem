using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Bookify.Logic.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _uow;

        public BookingService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var overlapping = await _uow.Bookings.Query()
                .Where(b => b.RoomId == roomId &&
                            b.Status != "Cancelled" &&
                            checkIn < b.CheckOutDate &&
                            checkOut > b.CheckInDate)
                .AnyAsync();

            return !overlapping;
        }

        public decimal CalculatePrice(decimal pricePerNight, DateTime checkIn, DateTime checkOut)
        {
            var nights = (checkOut - checkIn).Days;
            if (nights <= 0) throw new Exception("Invalid booking dates.");
            return nights * pricePerNight;
        }

        public async Task<Booking> CreateBookingAsync(int userId, int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (checkIn < DateTime.UtcNow)
                throw new Exception("Check-in date cannot be in the past.");
            if (checkOut <= checkIn)
                throw new Exception("Check-out must be after check-in.");

            var room = await _uow.Rooms.GetByIdAsync(roomId);
            if (room == null) throw new Exception("Room not found.");

            var available = await IsRoomAvailable(roomId, checkIn, checkOut);
            if (!available) throw new Exception("Room is not available for these dates.");

            var price = CalculatePrice(room.PricePerNight, checkIn, checkOut);


            using var transaction = await _uow.BeginTransactionAsync();
            try
            {
                var booking = new Booking
                {
                    UserId = userId,
                    RoomId = roomId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    TotalAmount = price,
                    Status = "PendingPayment",
                    CreatedAt = DateTime.UtcNow
                };

                await _uow.Bookings.AddAsync(booking);
                await _uow.SaveChangesAsync();
                await transaction.CommitAsync();

                return booking;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        public async Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId)
        {
            return await _uow.Bookings.Query()
                                      .Where(b => b.UserId == userId)
                                      .ToListAsync();
        }



        public async Task<Booking> GetBookingDetailsAsync(int bookingId)
        {
            var booking = await _uow.Bookings.GetByIdAsync(bookingId);
            return booking;
        }

        public async Task<bool> CancelBookingAsync(int bookingId)
        {
            var booking = await _uow.Bookings.GetByIdAsync(bookingId);
            if (booking == null) return false;

            booking.Status = "Cancelled";
            _uow.Bookings.Update(booking);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task AutoCancelUnpaidBookings()
        {
            var expiration = DateTime.UtcNow.AddMinutes(-30);

            var unpaid = await _uow.Bookings.Query()
                .Where(b => b.Status == "PendingPayment" && b.CreatedAt <= expiration)
                .ToListAsync();

            if (unpaid.Any())
            {
                foreach (var b in unpaid)
                {
                    b.Status = "Cancelled";

                }
                await _uow.SaveChangesAsync();
            }
        }
    }
}


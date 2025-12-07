using Bookify.Core.Entities;
using Bookify.Data;
using Bookify.Data.Interfaces;
using Bookify.Data.Repositories;
using Bookify.Logic.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bookify.Tests.Services
{
    public class BookingServiceTests : IDisposable
    {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _uow;
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _uow = new UnitOfWork(_context);
            _service = new BookingService(_uow);

            // Seed test data
            SeedData();
        }

        private void SeedData()
        {
            var roomType = new RoomType
            {
                RoomTypeId = 1,
                RName = "Deluxe",
                Price = 100,
                Description = "Deluxe Room"
            };

            var room = new Room
            {
                RoomId = 1,
                RoomNumber = "101",
                FloorNumber = 1,
                RoomTypeId = 1,
                IsAvailable = true,
                RoomType = roomType
            };

            _context.RoomTypes.Add(roomType);
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        [Fact]
        public async Task CalculatePrice_ValidDates_ReturnsCorrectPrice()
        {
            // Arrange
            var pricePerNight = 100m;
            var checkIn = DateTime.Today.AddDays(1);
            var checkOut = DateTime.Today.AddDays(4);

            // Act
            var result = _service.CalculatePrice(pricePerNight, checkIn, checkOut);

            // Assert
            Assert.Equal(300m, result); // 3 nights * 100
        }

        [Fact]
        public async Task IsRoomAvailable_AvailableRoom_ReturnsTrue()
        {
            // Arrange
            var roomId = 1;
            var checkIn = DateTime.Today.AddDays(10);
            var checkOut = DateTime.Today.AddDays(13);

            // Act
            var result = await _service.IsRoomAvailable(roomId, checkIn, checkOut);

            // Assert
            Assert.True(result);
        }

        public void Dispose()
        {
            _context?.Dispose();
            _uow?.Dispose();
        }
    }
}


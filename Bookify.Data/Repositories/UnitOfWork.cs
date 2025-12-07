using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;


namespace Bookify.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IGenericRepository<Room> Rooms { get; }
        public IGenericRepository<RoomType> RoomTypes { get; }
        public IGenericRepository<Booking> Bookings { get; }
        public IGenericRepository<Payment> Payments { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Rooms = new GenericRepository<Room>(_context);
            RoomTypes = new GenericRepository<RoomType>(_context);
            Bookings = new GenericRepository<Booking>(_context);
            Payments = new GenericRepository<Payment>(_context);
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<IDbContextTransaction> BeginTransactionAsync() => await _context.Database.BeginTransactionAsync();

        public void Dispose() => _context.Dispose();
    }

}

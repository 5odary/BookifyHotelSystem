using Bookify.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Bookify.Data.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Room> Rooms { get; }
        IGenericRepository<RoomType> RoomTypes { get; }
        IGenericRepository<Booking> Bookings { get; }
        IGenericRepository<Payment> Payments { get; }
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
         
        }

    

}

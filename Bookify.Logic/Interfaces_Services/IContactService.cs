using Bookify.Core.Entities;

namespace Bookify.Logic.Interfaces
{
    public interface IContactService
    {
        Task<ContactMessage> CreateContactMessageAsync(string name, string email, string message);
        Task<IEnumerable<ContactMessage>> GetAllMessagesAsync();
        Task<ContactMessage?> GetMessageByIdAsync(int id);
        Task<bool> MarkAsReadAsync(int id);
        Task<bool> DeleteMessageAsync(int id);
    }
}


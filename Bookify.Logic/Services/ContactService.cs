using Bookify.Core.Entities;
using Bookify.Data;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Logic.Services
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ContactMessage> CreateContactMessageAsync(string name, string email, string message)
        {
            var contactMessage = new ContactMessage
            {
                Name = name,
                Email = email,
                Message = message,
                Date = DateTime.Now,
                IsRead = false
            };

            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();
            return contactMessage;
        }

        public async Task<IEnumerable<ContactMessage>> GetAllMessagesAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<ContactMessage?> GetMessageByIdAsync(int id)
        {
            return await _context.ContactMessages.FindAsync(id);
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null) return false;

            message.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMessageAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null) return false;

            _context.ContactMessages.Remove(message);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}


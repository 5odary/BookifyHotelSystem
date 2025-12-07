using Bookify.Core.DTOs.Auth;
using Bookify.Core.Entities;

namespace Bookify.Logic.Interfaces
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(int userId);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(int userId, UpdateUserDto updateDto);
        Task<bool> DeleteUserAsync(int userId);
        Task<IEnumerable<ApplicationUser>> GetUsersByRoleAsync(string role);
    }
}


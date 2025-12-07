using Bookify.Core.DTOs.Auth;
using Bookify.Core.Entities;
using Bookify.Data.Interfaces;
using Bookify.Logic.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Bookify.Logic.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUnitOfWork uow, UserManager<ApplicationUser> userManager)
        {
            _uow = uow;
            _userManager = userManager;
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(int userId)
        {
            return await _userManager.FindByIdAsync(userId.ToString());
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            return _userManager.Users.ToList();
        }

        public async Task<bool> UpdateUserAsync(int userId, UpdateUserDto updateDto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            user.FirstName = updateDto.Name ?? user.FirstName;
            user.PhoneNumber = updateDto.PhoneNumber ?? user.PhoneNumber;

            if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
            {
                var setEmailResult = await _userManager.SetEmailAsync(user, updateDto.Email);
                if (!setEmailResult.Succeeded) return false;

                var setUserNameResult = await _userManager.SetUserNameAsync(user, updateDto.Email);
                if (!setUserNameResult.Succeeded) return false;
            }


            //  ÕœÌÀ «·»«”Ê—œ
            if (!string.IsNullOrEmpty(updateDto.Password))
            {
                var removePassword = await _userManager.RemovePasswordAsync(user);
                if (!removePassword.Succeeded) return false;

                var addPassword = await _userManager.AddPasswordAsync(user, updateDto.Password);
                if (!addPassword.Succeeded) return false;
            }


            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

       
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsersByRoleAsync(string role)
        {
            return await _userManager.GetUsersInRoleAsync(role);
        }
    }
}


using AuthAPI.DTOs;
using AuthAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public interface IUserService
    {
        Task<UserProfileResponse?> GetUserProfileAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, UpdateProfileRequest request);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<object>> GetUserEntitiesAsync(int userId);
    }
}
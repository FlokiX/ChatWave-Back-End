using MyChatApp.Application.Services.ChatLogic;
using MyChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Application.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetUserByIdAsync(Guid userId);
        Task<User?> FindByUsernameAsync(string username);
        Task<DateTime?> GetLastSeenAsync(Guid userId);
        Task UpdateLastSeenAsync(Guid userId, DateTime lastSeen);
        Task<bool> GetIsOnlineAsync(Guid userId);
        Task UpdateIsOnlineAsync(Guid userId, bool isOnline);
        Task<UserProfileDto> GetUserProfileAsync(Guid userId);
        Task UpdateAvatarUrlAsync(Guid userId, string avatarUrl);
        Task DeleteAvatarUrlAsync(Guid userId);
        Task<User> UpdateUsernameAsync(Guid userId, string username);
        Task<User> UpdateEmailAsync(Guid userId, string email);
        Task<User> UpdateDisplayNameAsync(Guid userId, string displayName);
        Task<User> UpdateBirthDateAsync(Guid userId, DateTime birthDate);
        
    }
}

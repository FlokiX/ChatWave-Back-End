using MyChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<DateTime?> GetLastSeenAsync(Guid userId);
        Task UpdateLastSeenAsync(Guid userId, DateTime lastSeen);
        Task<bool> GetIsOnlineAsync(Guid userId);
        Task UpdateIsOnlineAsync(Guid userId, bool isOnline);
        Task<string?> GetAvatarUrlAsync(Guid userId);
        Task UpdateAvatarUrlAsync(Guid userId, string? photoUrl);
        Task DeleteAvatarUrlAsync(Guid userId);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task UpdateProfileAsync(User user);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}

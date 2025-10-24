using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using MyChatApp.Domain.ValueObjects;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MyChatApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        // Получить пользователя по Id
        public async Task<User?> GetByIdAsync(Guid id) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        // Получить пользователя по email
        public async Task<User?> GetByEmailAsync(string email)
        {
            var emailVo = Email.Create(email);
            if (!emailVo.IsSuccess)
                return null;

            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == emailVo.Value);
        }

        // Получить пользователя по username
        public async Task<User?> GetByUsernameAsync(string username)
        {
            var usernameVo = Username.Create(username);
            if (!usernameVo.IsSuccess)
                return null;

            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == usernameVo.Value);
        }

        // Получить время последнего посещения
        public async Task<DateTime?> GetLastSeenAsync(Guid userId)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.LastSeen)
                .FirstOrDefaultAsync();
        }

        // Обновить время последнего посещения
        public async Task UpdateLastSeenAsync(Guid userId, DateTime lastSeen)
        {
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(u => u.LastSeen, lastSeen));
        }

        // Проверить онлайн-статус
        public async Task<bool> GetIsOnlineAsync(Guid userId)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.IsOnline)
                .FirstOrDefaultAsync();
        }

        // Обновить онлайн-статус
        public async Task UpdateIsOnlineAsync(Guid userId, bool isOnline)
        {
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(u => u.IsOnline, isOnline));
        }

        // Получить URL аватара
        public async Task<string?> GetAvatarUrlAsync(Guid userId)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.PhotoUrl)
                .FirstOrDefaultAsync();
        }

        // Обновить URL аватара
        public async Task UpdateAvatarUrlAsync(Guid userId, string? photoUrl)
        {
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(u => u.PhotoUrl, photoUrl));
        }

        // Удалить URL аватара
        public async Task DeleteAvatarUrlAsync(Guid userId)
        {
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(u => u.PhotoUrl, (string?)null));
        }

        // Добавить нового пользователя
        public async Task AddAsync(User user) =>
            await _context.Users.AddAsync(user);

        // Обновить пользователя 
        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        // Удалить пользователя
        public async Task DeleteAsync(Guid id)
        {
            var user = await GetByIdAsync(id);
            if (user != null)
                _context.Users.Remove(user);
        }

        // Сохранить изменения
        public async Task SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        
        public async Task UpdateProfileAsync(User user)
        {
            if (user == null || user.Id == Guid.Empty)
                throw new ArgumentException("Некорректный пользователь");

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}

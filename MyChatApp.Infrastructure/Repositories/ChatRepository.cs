using Microsoft.EntityFrameworkCore;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Infrastructure.Data;

namespace MyChatApp.Infrastructure.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }



        // Получить чат по Id с подгрузкой сообщений и пользователей
        public async Task<Chat?> GetByIdAsync(Guid id)
        {
            return await _context.Chats
                .Include(c => c.Messages)
                .Include(c => c.User1)
                .Include(c => c.User2)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Получить чат между двумя пользователями по их Id
        public async Task<Chat?> GetByUsersAsync(Guid userId1, Guid userId2)
        {
            if (userId1 == Guid.Empty || userId2 == Guid.Empty)
                throw new ArgumentException("Идентификаторы пользователей не могут быть пустыми.");

            // Упорядочиваем Id, чтобы всегда искать в одном порядке
            var (first, second) = userId1.CompareTo(userId2) < 0
                ? (userId1, userId2)
                : (userId2, userId1);

            // Проверяем, существуют ли оба пользователя
            var user1Exists = await _context.Users.AnyAsync(u => u.Id == first);
            var user2Exists = await _context.Users.AnyAsync(u => u.Id == second);

            if (!user1Exists || !user2Exists)
                return null; 

         
            return await _context.Chats
                .Include(c => c.Messages)
                .Include(c => c.User1)
                .Include(c => c.User2)
                .FirstOrDefaultAsync(c => c.UserId1 == first && c.UserId2 == second);
        }

        
        public async Task AddAsync(Chat chat)
        {
            await _context.Chats.AddAsync(chat);
        }

        
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(Guid chatId)
        {
            var chat = await _context.Chats.FindAsync(chatId);
            if (chat != null)
            {
                _context.Chats.Remove(chat);
                await _context.SaveChangesAsync();
            }
        }
    }
}

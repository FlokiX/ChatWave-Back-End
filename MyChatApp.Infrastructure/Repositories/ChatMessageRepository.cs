using Microsoft.EntityFrameworkCore;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyChatApp.Infrastructure.Repositories
{
    public class ChatMessageRepository : IChatMessageRepository
    {
        private readonly AppDbContext _context;

        public ChatMessageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ChatMessage?> GetByIdAsync(Guid id)
        {
            return await _context.ChatMessages
                .Include(m => m.Sender)
                .Include(m => m.Chat)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<ChatMessage>> GetMessagesByChatIdAsync(Guid chatId)
        {
            return await _context.ChatMessages
                .Where(m => m.ChatId == chatId)
                .OrderBy(m => m.SentAt)
                .Include(m => m.Sender)
                .ToListAsync();
        }

        public async Task AddAsync(ChatMessage message)
        {
            await _context.ChatMessages.AddAsync(message);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Отметить одно сообщение как прочитанное
        public async Task MarkAsReadAsync(Guid messageId)
        {
            var message = await _context.ChatMessages.FindAsync(messageId);
            if (message != null && !message.IsRead)
            {
                message.MarkAsRead();
                await _context.SaveChangesAsync();
            }
        }

        // Отметить все сообщения чата как прочитанные, кроме отправленных текущим пользователем
        public async Task MarkAllAsReadAsync(Guid chatId, Guid userId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.ChatId == chatId && m.SenderId != userId && !m.IsRead)
                .ToListAsync();

            foreach (var msg in messages)
            {
                msg.MarkAsRead();
            }

            if (messages.Count > 0)
            {
                await _context.SaveChangesAsync();
            }
        }

        //ДЛЯ ХАБА Удалить все сообщения по chatId
        public async Task DeleteByChatIdAsync(Guid chatId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.ChatId == chatId)
                .ToListAsync();

            if (messages.Count > 0)
            {
                _context.ChatMessages.RemoveRange(messages);
                await _context.SaveChangesAsync();
            }
        }

        // Удалить конкретное сообщение
        public async Task DeleteMessageAsync(Guid messageId)
        {
            var message = await _context.ChatMessages.FindAsync(messageId);
            if (message != null)
            {
                _context.ChatMessages.Remove(message);
                await _context.SaveChangesAsync();
            }
        }
    }
}


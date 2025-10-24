using MyChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.Repositories
{
    public interface IChatMessageRepository
    {
        Task<ChatMessage?> GetByIdAsync(Guid id);
        Task<List<ChatMessage>> GetMessagesByChatIdAsync(Guid chatId);
        Task AddAsync(ChatMessage message);
        Task SaveChangesAsync();

        Task MarkAsReadAsync(Guid messageId);
        Task MarkAllAsReadAsync(Guid chatId, Guid userId);


        //ДЛЯ ХАБА
        Task DeleteByChatIdAsync(Guid chatId);
        Task DeleteMessageAsync(Guid messageId);
        
    }
}


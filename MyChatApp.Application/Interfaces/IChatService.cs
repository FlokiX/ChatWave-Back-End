using MyChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Application.Interfaces
{
    public interface IChatService
    {
        Task<List<ChatMessage>> GetMessagesAsync(Guid chatId);
        Task<ChatMessage> SendMessageAsync(Guid chatId, Guid senderId, string content);
        Task<Chat> CreateOrGetChatAsync(Guid userId1, Guid userId2);

        Task<ChatMessage?> GetMessageByIdAsync(Guid messageId);
        Task<Chat?> GetChatByIdAsync(Guid chatId);
        Task MarkMessageAsReadAsync(Guid messageId);
        Task MarkAllMessagesAsReadAsync(Guid chatId, Guid userId);
        // 1Получить чат между двумя пользователями
        Task<Chat?> GetChatBetweenUsersAsync(Guid userId1, Guid userId2);
        // Удалить все сообщения по chatId
        Task DeleteMessagesByChatIdAsync(Guid chatId);
        // Удалить сам чат
        Task DeleteChatAsync(Guid chatId);

    }
}

using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;

namespace MyChatApp.Application.Services.ChatLogic
{
    public class ChatService : IChatService
    {
        private readonly IChatMessageRepository _messageRepository;
        private readonly IChatRepository _chatRepository;

        public ChatService(IChatMessageRepository messageRepository, IChatRepository chatRepository)
        {
            _messageRepository = messageRepository;
            _chatRepository = chatRepository;
        }



        public async Task<Chat?> GetChatByIdAsync(Guid chatId)
        {
            return await _chatRepository.GetByIdAsync(chatId);
        }
        // Получить список сообщений по Id чата
        public async Task<List<ChatMessage>> GetMessagesAsync(Guid chatId)
        {
            return await _messageRepository.GetMessagesByChatIdAsync(chatId);
        }

        // Отправить новое сообщение в чат
        public async Task<ChatMessage> SendMessageAsync(Guid chatId, Guid senderId, string content)
        {
            var chat = await _chatRepository.GetByIdAsync(chatId);
            if (chat == null)
                throw new InvalidOperationException("Чат не найден.");

            var messageResult = ChatMessage.Create(chatId, senderId, content);
            if (!messageResult.IsSuccess)
                throw new InvalidOperationException(string.Join("; ", messageResult.Errors));

            var message = messageResult.Value!;

            await _messageRepository.AddAsync(message);
            await _messageRepository.SaveChangesAsync();

            return message;
        }

        // Создаёт новый чат между двумя пользователями или возвращает существующий
        public async Task<Chat> CreateOrGetChatAsync(Guid userId1, Guid userId2)
        {
            var existingChat = await _chatRepository.GetByUsersAsync(userId1, userId2);
            if (existingChat != null)
                return existingChat;

            var chatResult = Chat.Create(userId1, userId2);
            if (!chatResult.IsSuccess)
                throw new InvalidOperationException(string.Join("; ", chatResult.Errors));

            var newChat = chatResult.Value!;


            try
            {
                await _chatRepository.AddAsync(newChat);
                await _chatRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine(ex);
                if (ex.InnerException != null)
                    Console.WriteLine("Inner: " + ex.InnerException.Message);

                throw; 
            }

            return newChat;
        }

        // получить сообщение по ID
        public async Task<ChatMessage?> GetMessageByIdAsync(Guid messageId)
        {
            return await _messageRepository.GetByIdAsync(messageId);
        }
        public async Task MarkMessageAsReadAsync(Guid messageId)
        {
            await _messageRepository.MarkAsReadAsync(messageId);
        }
        public async Task MarkAllMessagesAsReadAsync(Guid chatId, Guid userId)
        {
            await _messageRepository.MarkAllAsReadAsync(chatId, userId);
        }
        // Получить чат между двумя пользователями
        public async Task<Chat?> GetChatBetweenUsersAsync(Guid userId1, Guid userId2)
        {
            return await _chatRepository.GetByUsersAsync(userId1, userId2);
        }

        // Удалить все сообщения по chatId
        public async Task DeleteMessagesByChatIdAsync(Guid chatId)
        {
            await _messageRepository.DeleteByChatIdAsync(chatId);
            await _messageRepository.SaveChangesAsync();
        }

        // Удалить сам чат
        public async Task DeleteChatAsync(Guid chatId)
        {
            await _chatRepository.DeleteAsync(chatId);
            await _chatRepository.SaveChangesAsync();
        }
    }
}

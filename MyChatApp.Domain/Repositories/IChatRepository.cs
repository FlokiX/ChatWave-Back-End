using MyChatApp.Domain.Entities;

namespace MyChatApp.Domain.Repositories
{
    public interface IChatRepository
    {
        Task<Chat?> GetByIdAsync(Guid id);
        Task<Chat?> GetByUsersAsync(Guid userId1, Guid userId2);
        Task AddAsync(Chat chat);
        Task SaveChangesAsync();
        // удалить чат по Id
        Task DeleteAsync(Guid chatId);
        
    }
}

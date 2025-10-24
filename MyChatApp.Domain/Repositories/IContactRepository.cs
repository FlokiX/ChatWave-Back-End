using MyChatApp.Domain.Entities;

namespace MyChatApp.Domain.Repositories
{
    public interface IContactRepository
    {
        Task AddAsync(Contact contact);
        Task<Contact?> GetByIdAsync(Guid id);

        Task<List<Contact>> GetByOwnerIdAsync(Guid ownerUserId);
        Task<Contact?> GetByOwnerAndContactAsync(Guid ownerUserId, Guid contactUserId);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}

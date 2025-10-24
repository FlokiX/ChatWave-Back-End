using MyChatApp.Domain.Entities;

namespace MyChatApp.Application.Interfaces
{
    public interface IContactService
    {
        Task<List<Contact>> GetContactsForUserAsync(Guid userId);
        Task<Result<Contact>> AddContactAsync(Guid ownerId, string contactUsername);
        Task<Result> RemoveContactAsync(Guid ownerUserId, Guid contactId);


    }
}

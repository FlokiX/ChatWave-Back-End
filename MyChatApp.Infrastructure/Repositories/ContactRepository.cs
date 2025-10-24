using Microsoft.EntityFrameworkCore;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Infrastructure.Data;

namespace MyChatApp.Infrastructure.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        // Асинхронно добавляет новый контакт в контекст 
        public async Task AddAsync(Contact contact) =>
            await _context.Contacts.AddAsync(contact);

        // Получает контакт по Id или возвращает null, если не найден
        public async Task<Contact?> GetByIdAsync(Guid id) =>
            await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);

        // Получает список всех контактов, принадлежащих пользователю с ownerUserId
        public async Task<List<Contact>> GetByOwnerIdAsync(Guid ownerUserId) =>
            await _context.Contacts.Where(c => c.OwnerUserId == ownerUserId).ToListAsync();

        
        public async Task<Contact?> GetByOwnerAndContactAsync(Guid ownerUserId, Guid contactUserId)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(c => c.OwnerUserId == ownerUserId && c.ContactUserId == contactUserId);
        }

        // Удаляет контакт по Id, если он существует 
        public async Task DeleteAsync(Guid id)
        {
            var contact = await GetByIdAsync(id);
            if (contact != null)
                _context.Contacts.Remove(contact);
        }

       
        public async Task SaveChangesAsync() =>
            await _context.SaveChangesAsync();
    }
}

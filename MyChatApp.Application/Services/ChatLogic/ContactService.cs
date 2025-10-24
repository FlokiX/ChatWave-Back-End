using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;

namespace MyChatApp.Application.Services
{
    public class ContactService : IContactService
    {
        private readonly IUserService _userService;
        private readonly IContactRepository _contactRepository;
        private readonly IChatRepository _chatRepository;

        public ContactService(IUserService userService, IContactRepository contactRepository, IChatRepository chatRepository)
        {
            _userService = userService;
            _contactRepository = contactRepository;
            _chatRepository = chatRepository;
        }

        // Получить все контакты пользователя по его Id
        public async Task<List<Contact>> GetContactsForUserAsync(Guid userId)
        {
            return await _contactRepository.GetByOwnerIdAsync(userId);
        }
        // Добавить новый контакт для пользователя по username цели
        public async Task<Result<Contact>> AddContactAsync(Guid ownerUserId, string targetUsername)
        {
            var targetUser = await _userService.FindByUsernameAsync(targetUsername);
            if (targetUser == null)
                return Result<Contact>.Failure(new List<string> { "Пользователь не найден." });

            if (ownerUserId == targetUser.Id)
                return Result<Contact>.Failure(new List<string> { "Нельзя добавить самого себя в контакты." });

            // Получаем существующий чат, если есть
            var existingChat = await _chatRepository.GetByUsersAsync(ownerUserId, targetUser.Id);


            // Создаём новый контакт с данными пользователя и возможным чат Id
            var contactResult = Contact.Create(
                ownerUserId: ownerUserId,
                contactUserId: targetUser.Id,
                chatId: existingChat?.Id,
                displayName: targetUser.DisplayName.Value,
                photoUrl: null
            );

            if (!contactResult.IsSuccess)
                return Result<Contact>.Failure(contactResult.Errors);

            var contact = contactResult.Value!;

            await _contactRepository.AddAsync(contact);
            await _contactRepository.SaveChangesAsync();

            return Result<Contact>.Success(contact);
        }
        public async Task<Result> RemoveContactAsync(Guid ownerUserId, Guid contactId)
        {
            var contact = await _contactRepository.GetByOwnerAndContactAsync(ownerUserId, contactId);

            if (contact == null)
                return Result.Failure(new List<string> { "Контакт не найден." });

            if (contact.OwnerUserId != ownerUserId)
                return Result.Failure(new List<string> { "Вы не можете удалить чужой контакт." });

            await _contactRepository.DeleteAsync(contact.Id);
            await _contactRepository.SaveChangesAsync();

            return Result.Success();
        }


    }
}

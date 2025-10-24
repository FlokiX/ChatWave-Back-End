using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.Entities
{
    public class Contact
    {
        
        public Guid Id { get; private set; }
        public Guid OwnerUserId { get; private set; }
        public Guid ContactUserId { get; private set; }
        public Guid? ChatId { get; private set; }
        public string DisplayName { get; private set; } = null!;
        public string? PhotoUrl { get; private set; }

        
        private Contact() { }

        public User OwnerUser { get; private set; } = null!;
        public User ContactUser { get; private set; } = null!;
        public Chat Chat { get; private set; } = null!;


        private Contact(Guid ownerUserId, Guid contactUserId, Guid? chatId, string displayName, string? photoUrl)
        {
            Id = Guid.NewGuid();
            OwnerUserId = ownerUserId;
            ContactUserId = contactUserId;
            ChatId = chatId;
            DisplayName = displayName;
            PhotoUrl = photoUrl;
        }

        public static Result<Contact> Create(Guid ownerUserId, Guid contactUserId, Guid? chatId, string displayName, string? photoUrl)
        {
            var errors = new List<string>();

            if (ownerUserId == Guid.Empty)
                errors.Add("Идентификатор владельца контакта не может быть пустым.");

            bool isSelfSnapshot = contactUserId == Guid.Empty && chatId == Guid.Empty;

           
            if (contactUserId == Guid.Empty && !isSelfSnapshot)
                errors.Add("Идентификатор контакта не может быть пустым, кроме как для снимка самого себя.");


            if (string.IsNullOrWhiteSpace(displayName))
                errors.Add("Имя контакта не может быть пустым.");
            else if (displayName.Length > 100)
                errors.Add("Имя контакта не должно превышать 100 символов.");

            if (photoUrl != null)
            {
                if (photoUrl.Length > 500)
                {
                    errors.Add("Ссылка на фото не должна превышать 500 символов.");
                }
                else if (!IsValidUrl(photoUrl))
                {
                    errors.Add("Ссылка на фото недействительна.");
                }
            }

            if (errors.Count > 0)
                return Result<Contact>.Failure(errors);

            var contact = new Contact(ownerUserId, contactUserId, chatId, displayName, photoUrl);
            return Result<Contact>.Success(contact);
        }


        public void UpdateInfo(string newDisplayName, string? newPhotoUrl)
        {
            if (!string.IsNullOrWhiteSpace(newDisplayName) && newDisplayName.Length <= 100)
            {
                DisplayName = newDisplayName;
            }

            if (newPhotoUrl == null || (newPhotoUrl.Length <= 500 && IsValidUrl(newPhotoUrl)))
            {
                PhotoUrl = newPhotoUrl;
            }
        }

        private static bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}

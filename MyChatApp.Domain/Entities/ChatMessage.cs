using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MyChatApp.Domain.Entities
{
    public class ChatMessage
    {
        public Guid Id { get; private set; }
        public Guid ChatId { get; private set; }
        public Guid SenderId { get; private set; }

        public string Content { get; private set; } = null!;
        public DateTime SentAt { get; private set; }
        public bool IsRead { get; private set; }


      
        [JsonIgnore]
        public Chat Chat { get; private set; } = null!;

        [JsonIgnore]
        public User Sender { get; private set; } = null!;

        private ChatMessage() { }

        public static Result<ChatMessage> Create(Guid chatId, Guid senderId, string content)
        {
            var errors = new List<string>();

            if (chatId == Guid.Empty)
                errors.Add("ChatId не может быть пустым.");
            if (senderId == Guid.Empty)
                errors.Add("SenderId не может быть пустым.");
            if (string.IsNullOrWhiteSpace(content))
                errors.Add("Сообщение не может быть пустым.");

            if (errors.Count > 0)
                return Result<ChatMessage>.Failure(errors);

            return Result<ChatMessage>.Success(new ChatMessage
            {
                Id = Guid.NewGuid(),
                ChatId = chatId,
                SenderId = senderId,
                Content = content.Trim(),
                SentAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        public void MarkAsRead()
        {
            IsRead = true;
        }

    }

}

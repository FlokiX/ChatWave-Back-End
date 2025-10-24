using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MyChatApp.Domain.Entities
{
    public class Chat
    {
        public Guid Id { get; private set; }

        public Guid UserId1 { get; private set; }
        public Guid UserId2 { get; private set; }

        [JsonIgnore]
        public User User1 { get; private set; } = null!;

        [JsonIgnore]
        public User User2 { get; private set; } = null!;

        [JsonIgnore]
        public List<ChatMessage> Messages { get; private set; } = new();

        private Chat() { }

        private Chat(Guid userId1, Guid userId2)
        {
            Id = Guid.NewGuid();
            UserId1 = userId1;
            UserId2 = userId2;
        }

        public static Result<Chat> Create(Guid userId1, Guid userId2)
        {
            var errors = new List<string>();

            if (userId1 == Guid.Empty)
                errors.Add("UserId1 не может быть пустым.");
            if (userId2 == Guid.Empty)
                errors.Add("UserId2 не может быть пустым.");
            if (userId1 == userId2)
                errors.Add("UserId1 и UserId2 не могут быть одинаковыми.");

            if (errors.Count > 0)
                return Result<Chat>.Failure(errors);

            var (first, second) = userId1.CompareTo(userId2) < 0
                ? (userId1, userId2)
                : (userId2, userId1);

            return Result<Chat>.Success(new Chat(first, second));
        }
    }

}

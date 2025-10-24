using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.ValueObjects
{
    public sealed class Username : ValueObject
    {
        public string Value { get; }

        private Username(string value)
        {
            Value = value;
        }

        public static Result<Username> Create(string username)
        {
            if (string.IsNullOrWhiteSpace(username) || !username.StartsWith("@") || username.Length < 3 || username.Length > 20)
                return Result<Username>.Failure(new List<string> { "Имя пользователя должно начинаться с «@» и содержать от 3 до 20 символов." });

            return Result<Username>.Success(new Username(username));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

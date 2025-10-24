using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.ValueObjects
{
    public sealed class DisplayName : ValueObject
    {
        public string Value { get; }

        private DisplayName(string value)
        {
            Value = value;
        }

        public static Result<DisplayName> Create(string displayName)
        {
            if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > 50)
                return Result<DisplayName>.Failure(new List<string> { "Отображаемое имя является обязательным и не должно превышать 50 символов." });

            return Result<DisplayName>.Success(new DisplayName(displayName));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.ValueObjects
{
    public sealed class Email : ValueObject
    {
        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        public static Result<Email> Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result<Email>.Failure(new List<string> { "Email является обязательным." });

            try
            {
               
                var mailAddress = new System.Net.Mail.MailAddress(email);
                if (mailAddress.Address != email) 
                    return Result<Email>.Failure(new List<string> { "Некорректный формат email." });
            }
            catch
            {
                return Result<Email>.Failure(new List<string> { "Некорректный формат email." });
            }

            return Result<Email>.Success(new Email(email));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

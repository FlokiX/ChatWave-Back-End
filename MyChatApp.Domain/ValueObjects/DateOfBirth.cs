using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Domain.ValueObjects
{
    public sealed class DateOfBirth : ValueObject
    {
        public DateTime Value { get; }

        private DateOfBirth(DateTime value)
        {
            Value = value;
        }

        public static Result<DateOfBirth> Create(DateTime dob)
        {
            var today = DateTime.Today;
            var errors = new List<string>();

            if (dob >= today)
                errors.Add("Дата рождения должна быть в прошлом.");
            if (dob < today.AddYears(-120))
                errors.Add("Дата рождения не может быть старше 120 лет.");

            if (errors.Any())
                return Result<DateOfBirth>.Failure(errors);

            return Result<DateOfBirth>.Success(new DateOfBirth(dob));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

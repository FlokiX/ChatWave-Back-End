using MyChatApp.Domain.ValueObjects;
using System.Text.RegularExpressions;

public sealed class PasswordHash : ValueObject
{
    public string Value { get; }

    private PasswordHash(string value)
    {
        Value = value;
    }

    public static Result<PasswordHash> Create(string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
            errors.Add("Password is required.");
        else
        {
            if (password.Length < 8)
                errors.Add("Пароль должен содержать не менее 8 символов.");
            if (!Regex.IsMatch(password, @"[A-Z]"))
                errors.Add("Пароль должен содержать хотя бы одну заглавную букву.");
            if (!Regex.IsMatch(password, @"[a-z]"))
                errors.Add("Пароль должен содержать хотя бы одну строчную букву.");
            if (!Regex.IsMatch(password, @"[0-9]"))
                errors.Add("Пароль должен содержать хотя бы одну цифру.");
            if (!Regex.IsMatch(password, @"[\W_]"))
                errors.Add("Пароль должен содержать хотя бы один специальный символ.");
        }

        if (errors.Any())
            return Result<PasswordHash>.Failure(errors);

        return Result<PasswordHash>.Success(new PasswordHash(BCrypt.Net.BCrypt.HashPassword(password)));
    }
    public static PasswordHash FromHash(string hash)
    {
        return new PasswordHash(hash);
    }


    public bool Verify(string rawPassword)
    {
        return BCrypt.Net.BCrypt.Verify(rawPassword, Value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}

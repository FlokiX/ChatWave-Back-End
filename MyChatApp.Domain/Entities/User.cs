using MyChatApp.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace MyChatApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public Username Username { get; private set; }
        public DisplayName DisplayName { get; private set; }
        public Email Email { get; private set; }
        public PasswordHash PasswordHash { get; private set; }
        public DateOfBirth DateOfBirth { get; private set; }
        public DateTime? LastSeen { get; private set; }

       
        public string? PhotoUrl { get; private set; }

        private readonly List<Contact> _contacts = new();
        public IReadOnlyCollection<Contact> Contacts => _contacts;

        public bool IsOnline { get; private set; } = false;

        private User()
        {
        }

        public static Result<User> Create(
            string username,
            string email,
            string password,
            string displayName,
            DateTime dob)
        {
            var usernameResult = Username.Create(username);
            var emailResult = Email.Create(email);
            var passwordResult = PasswordHash.Create(password);
            var displayNameResult = DisplayName.Create(displayName);
            var dobResult = DateOfBirth.Create(dob);

            var errors = new List<string>();
            errors.AddRange(usernameResult.Errors);
            errors.AddRange(emailResult.Errors);
            errors.AddRange(passwordResult.Errors);
            errors.AddRange(displayNameResult.Errors);
            errors.AddRange(dobResult.Errors);

            if (errors.Any())
                return Result<User>.Failure(errors);

            return Result<User>.Success(new User
            {
                Id = Guid.NewGuid(),
                Username = usernameResult.Value!,
                Email = emailResult.Value!,
                DisplayName = displayNameResult.Value!,
                PasswordHash = passwordResult.Value!,
                DateOfBirth = dobResult.Value!,
                PhotoUrl = null // при создании аватара нет
            });
        }



        public void UpdateLastSeen(DateTime lastSeen)
        {
            LastSeen = lastSeen;
        }

        public void SetOnline(bool isOnline)
        {
            IsOnline = isOnline;
        }

        public void SetOffline()
        {
            IsOnline = false;
            LastSeen = DateTime.UtcNow;
        }

        public void AddContact(Contact contact)
        {
            if (!_contacts.Any(c => c.ContactUserId == contact.ContactUserId))
            {
                _contacts.Add(contact);
            }
        }

        //  обновления URL аватара
        public void UpdatePhotoUrl(string? photoUrl)
        {
            PhotoUrl = photoUrl;
        }

        public bool UpdateUsername(string username)
        {
            try
            {
                Username = Username.Create(username).Value;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateEmail(string email)
        {
            try
            {
                Email = Email.Create(email).Value;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateDisplayName(string displayName)
        {
            try
            {
                DisplayName = DisplayName.Create(displayName).Value;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateDateOfBirth(DateTime dob)
        {
            try
            {
                DateOfBirth = DateOfBirth.Create(dob).Value;
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}


public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public List<string> Errors { get; }

    private Result(bool success, T? value, List<string> errors)
    {
        IsSuccess = success;
        Value = value;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(true, value, new());
    public static Result<T> Failure(List<string> errors) => new(false, default, errors);
}


public class Result
{
    public bool IsSuccess { get; }
    public List<string> Errors { get; }

    private Result(bool success, List<string> errors)
    {
        IsSuccess = success;
        Errors = errors;
    }

    public static Result Success() => new(true, new());
    public static Result Failure(List<string> errors) => new(false, errors);
}

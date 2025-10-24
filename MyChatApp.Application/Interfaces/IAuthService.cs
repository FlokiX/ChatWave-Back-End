using MyChatApp.Domain.Entities;

namespace MyChatApp.Application.Interfaces;

public interface IAuthService
{
    Task<User> RegisterAsync(string username, string displayName, string email, string password, DateTime dateOfBirth);
    Task<User?> LoginAsync(string username, string password);
}

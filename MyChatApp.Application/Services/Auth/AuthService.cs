using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Domain.ValueObjects;

namespace MyChatApp.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> RegisterAsync(string username, string displayName, string email, string password, DateTime dateOfBirth)
        {
            // Проверяем, существует ли уже пользователь с таким username
            var existing = await _userRepository.GetByUsernameAsync(username);
            if (existing != null)
                throw new InvalidOperationException("Пользователь с таким логином уже существует.");

           
            var userResult = User.Create(username, email, password, displayName, dateOfBirth);
            if (!userResult.IsSuccess)
                throw new InvalidOperationException(string.Join("; ", userResult.Errors));

            var user = userResult.Value!;

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user;
        }


        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
                return null;
            Console.WriteLine(user.PasswordHash.Value);
            

            bool isPasswordCorrect = user.PasswordHash.Verify(password);
            if (!isPasswordCorrect)
                return null;

            return user;
        }


    }
}

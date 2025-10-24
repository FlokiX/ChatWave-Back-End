using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.Repositories;
using MyChatApp.Domain.ValueObjects;
using System;
using System.Threading.Tasks;

namespace MyChatApp.Application.Services.ChatLogic
{

    public class UserProfileDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string PhotoUrl { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool IsOnline { get; set; }
        public DateTime? LastSeen { get; set; }
    }
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserProfileDto> GetUserProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new ArgumentException("User not found");

            return new UserProfileDto
            {
                UserId = user.Id,
                Username = user.Username.Value,
                Email = user.Email.Value,
                DisplayName = user.DisplayName.Value,
                PhotoUrl = user.PhotoUrl,
                BirthDate = user.DateOfBirth.Value,
                IsOnline = user.IsOnline,
                LastSeen = user.LastSeen
            };
        }
        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty");

            return await _userRepository.GetByIdAsync(userId);
        }
        public async Task<User?> FindByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username не может быть пустым.");

            return await _userRepository.GetByUsernameAsync(username);
        }
        public async Task<DateTime?> GetLastSeenAsync(Guid userId)
        {
            return await _userRepository.GetLastSeenAsync(userId);
        }
        public async Task UpdateLastSeenAsync(Guid userId, DateTime lastSeen)
        {
            await _userRepository.UpdateLastSeenAsync(userId, lastSeen);
        }
        public async Task<bool> GetIsOnlineAsync(Guid userId)
        {
            return await _userRepository.GetIsOnlineAsync(userId);
        }
        public async Task UpdateIsOnlineAsync(Guid userId, bool isOnline)
        {
            await _userRepository.UpdateIsOnlineAsync(userId, isOnline);
        }
        // метод обновления URL аватара
        public async Task UpdateAvatarUrlAsync(Guid userId, string avatarUrl)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty");

            await _userRepository.UpdateAvatarUrlAsync(userId, avatarUrl);
        }
        //  метод удаления URL аватара
        public async Task DeleteAvatarUrlAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty");

            await _userRepository.DeleteAvatarUrlAsync(userId);
        }
        public async Task<User> UpdateUsernameAsync(Guid userId, string username)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var updateResult = user.UpdateUsername(username);
            if (!updateResult)
                throw new ArgumentException("Invalid username format");

            await _userRepository.UpdateAsync(user);
            return user;
        }
        public async Task<User> UpdateEmailAsync(Guid userId, string email)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var updateResult = user.UpdateEmail(email);
            if (!updateResult)
                throw new ArgumentException("Invalid email format");

            await _userRepository.UpdateAsync(user);
            return user;
        }
        public async Task<User> UpdateDisplayNameAsync(Guid userId, string displayName)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var updateResult = user.UpdateDisplayName(displayName);
            if (!updateResult)
                throw new ArgumentException("Invalid display name format");

            await _userRepository.UpdateAsync(user);
            return user;
        }
        public async Task<User> UpdateBirthDateAsync(Guid userId, DateTime birthDate)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var updateResult = user.UpdateDateOfBirth(birthDate);
            if (!updateResult)
                throw new ArgumentException("Invalid birth date");

            await _userRepository.UpdateAsync(user);
            return user;
        }

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MyChatApp.API.DTO;

namespace MyChatApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IFileService _fileService;

        public UsersController(IUserService userService, IFileService fileService)
        {
            _userService = userService;
            _fileService = fileService;
        }


        // Получить пользователя по Id
        [HttpGet("id/{id}")]
        public async Task<ActionResult<User>> GetById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { Message = "Пользователь не найден" });

            return Ok(user);
        }


        // Получить по username
        [HttpGet("{username}")]
        public async Task<ActionResult<User>> GetByUsername(string username)
        {
            var user = await _userService.FindByUsernameAsync(username);
            if (user == null)
                return NotFound(new { Message = "Пользователь не найден" });

            return Ok(user);
        }

        // Загрузить/обновить аватар
        [Authorize]
        [HttpPost("avatar")]
        public async Task<ActionResult> UploadAvatar(IFormFile file)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Файл не выбран" });

            // Сохраняем новый файл
            var avatarUrl = await _fileService.SaveUserAvatarAsync(file);

            // Обновляем URL у пользователя
            await _userService.UpdateAvatarUrlAsync(Guid.Parse(userId), avatarUrl);

            return Ok(new { AvatarUrl = avatarUrl });
        }

        // Удалить аватар
        [Authorize]
        [HttpDelete("avatar")]
        public async Task<ActionResult> DeleteAvatar()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            await _userService.DeleteAvatarUrlAsync(Guid.Parse(userId));

            return Ok(new { Message = "Аватар удалён" });
        }

        // Обновить остальные данные профиля
        [Authorize]
        [HttpPut("{userId}")]
        public async Task<ActionResult> UpdateProfile(Guid userId, [FromBody] UpdateProfileDto updatedUser)
        {
            var jwtUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (jwtUserId == null || jwtUserId != userId.ToString())
                return Forbid();

          
            if (updatedUser.Username != null)
            {
                await _userService.UpdateUsernameAsync(userId, updatedUser.Username);
            }

            if (updatedUser.Email != null)
            {
                await _userService.UpdateEmailAsync(userId, updatedUser.Email);
            }

            if (updatedUser.DisplayName != null)
            {
                await _userService.UpdateDisplayNameAsync(userId, updatedUser.DisplayName);
            }

            if (updatedUser.BirthDate != null)
            {
                await _userService.UpdateBirthDateAsync(userId, updatedUser.BirthDate.Value);
            }

            return Ok(new { Message = "Профиль обновлён" });
        }

    }
}

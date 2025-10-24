using Microsoft.AspNetCore.Mvc;
using MyChatApp.API.DTO;
using MyChatApp.Application.Interfaces;
using MyChatApp.Application.Services.Auth; 
using System.Threading.Tasks;

namespace MyChatApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(IAuthService authService, JwtTokenService jwtTokenService)
    {
        _authService = authService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        try
        {
            // Регистрируем пользователя
            var user = await _authService.RegisterAsync(
                dto.Username,
                dto.DisplayName,
                dto.Email,
                dto.Password,
                dto.DateOfBirth
            );

            // Генерируем токен сразу после регистрации
            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new
            {
                Token = token,
                UserId = user.Id,
                Username = user.Username.Value,
                DisplayName = user.DisplayName.Value,
                Email = user.Email.Value,
                DateOfBirth = user.DateOfBirth.Value
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var user = await _authService.LoginAsync(dto.Username, dto.Password);
        if (user == null)
            return Unauthorized(new { Error = "Неверный логин или пароль." });

        // Генерируем токен
        var token = _jwtTokenService.GenerateToken(user);

        return Ok(new
        {
            Message = "Вход выполнен успешно.",
            Token = token,
            UserId = user.Id,
            Username = user.Username.Value,
            DisplayName = user.DisplayName.Value,
            Email = user.Email.Value,
            DateOfBirth = user.DateOfBirth.Value,
        });
    }
}

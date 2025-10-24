using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MyChatApp.Domain.Entities; 

public class JwtTokenService
{
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryMinutes;

    public JwtTokenService(IConfiguration configuration)
    {
        _secretKey = configuration["Jwt:SecretKey"]
            ?? throw new ArgumentNullException("Jwt:SecretKey не настроен");
        _issuer = configuration["Jwt:Issuer"] ?? "MyApp";
        _audience = configuration["Jwt:Audience"] ?? "MyAppClients";
        _expiryMinutes = configuration["Jwt:ExpiryMinutes"] != null
        ? Convert.ToInt32(configuration["Jwt:ExpiryMinutes"])
        : 60;

    }
    // Генерирует JWT-токен для пользователя с нужными claim'ами
    public string GenerateToken(User user)
    {
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username.Value),
        new Claim(ClaimTypes.Email, user.Email.Value),
        new Claim("DisplayName", user.DisplayName.Value),
        new Claim("DateOfBirth", user.DateOfBirth.Value.ToString("yyyy-MM-dd"))
    };

        // Добавляем PhotoUrl если оно указано
        if (!string.IsNullOrEmpty(user.PhotoUrl))
        {
            claims.Add(new Claim("PhotoUrl", user.PhotoUrl));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    // Валидирует токен и возвращает ClaimsPrincipal (контекст пользователя)
    public ClaimsPrincipal? ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);

        try
        {
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return principal;
        }
        catch
        {
            return null;
        }
    }

    public string? GetUserIdFromToken(string token)
    {
        var principal = ValidateToken(token);
        return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}

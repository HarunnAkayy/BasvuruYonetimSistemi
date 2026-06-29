using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BasvuruYonetimSistemi.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration) => _configuration = configuration;

    public string GenerateAccessToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("fullName", user.FullName)
        };

        if (user.CitizenId.HasValue)
            claims.Add(new Claim("citizenId", user.CitizenId.Value.ToString()));

        var expiryMinutes = int.Parse(jwtSettings["AccessTokenExpirationMinutes"] ?? "60");

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken() => Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Convert.ToBase64String(Guid.NewGuid().ToByteArray());

    public (string accessToken, string refreshToken, DateTime refreshTokenExpiry) CreateTokens(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var refreshDays = int.Parse(jwtSettings["RefreshTokenExpirationDays"] ?? "7");
        var refreshExpiry = DateTime.UtcNow.AddDays(refreshDays);

        return (GenerateAccessToken(user), GenerateRefreshToken(), refreshExpiry);
    }
}

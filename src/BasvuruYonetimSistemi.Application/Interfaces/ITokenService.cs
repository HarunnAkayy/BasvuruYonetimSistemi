using BasvuruYonetimSistemi.Domain.Entities;

namespace BasvuruYonetimSistemi.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    (string accessToken, string refreshToken, DateTime refreshTokenExpiry) CreateTokens(User user);
}

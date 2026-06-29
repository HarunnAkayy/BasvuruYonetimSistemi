using BasvuruYonetimSistemi.Application.DTOs.Auth;
using BasvuruYonetimSistemi.Application.Exceptions;
using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BasvuruYonetimSistemi.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<RefreshToken> _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IAuditService _auditService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IRepository<User> userRepository,
        IRepository<RefreshToken> refreshTokenRepository,
        ITokenService tokenService,
        IAuditService auditService,
        IUnitOfWork unitOfWork,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _auditService = auditService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.Query()
            .FirstOrDefaultAsync(u => u.UserName == request.UserName && u.IsActive, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Başarısız giriş denemesi: {UserName}", request.UserName);
            throw new UnauthorizedException("Kullanıcı adı veya şifre hatalı.");
        }

        var (accessToken, refreshToken, refreshExpiry) = _tokenService.CreateTokens(user);

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = refreshExpiry,
            CreatedDate = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
        await _auditService.LogAsync(user.Id, "Login", nameof(User), user.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Kullanıcı giriş yaptı: {UserName}", user.UserName);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = refreshExpiry,
            UserName = user.UserName,
            FullName = user.FullName,
            Role = user.Role.ToString()
        };
    }

    public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var storedToken = await _refreshTokenRepository.Query()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken && !t.IsRevoked, cancellationToken);

        if (storedToken is null || storedToken.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedException("Geçersiz veya süresi dolmuş refresh token.");

        if (!storedToken.User.IsActive)
            throw new UnauthorizedException("Kullanıcı hesabı aktif değil.");

        storedToken.IsRevoked = true;
        _refreshTokenRepository.Update(storedToken);

        var (accessToken, refreshToken, refreshExpiry) = _tokenService.CreateTokens(storedToken.User);

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = storedToken.UserId,
            Token = refreshToken,
            ExpiresAt = refreshExpiry,
            CreatedDate = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _auditService.LogAsync(storedToken.UserId, "RefreshToken", nameof(User), storedToken.UserId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = refreshExpiry,
            UserName = storedToken.User.UserName,
            FullName = storedToken.User.FullName,
            Role = storedToken.User.Role.ToString()
        };
    }
}

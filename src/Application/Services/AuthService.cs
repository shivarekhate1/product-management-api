using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Exceptions;
using Application.DTOs.Auth;
using Application.Interfaces;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IDateTimeProvider dateTimeProvider)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var userRepo = _unitOfWork.Repository<User>();
            var exists = userRepo.GetQueryable().Any(u => u.Username == request.Username);
            if (exists)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Username", new[] { $"Username '{request.Username}' is already taken." } }
                };
                throw new ValidationException(errors);
            }

            var user = new User
            {
                Username = request.Username,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = request.Role
            };

            await userRepo.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, string ipAddress, CancellationToken cancellationToken = default)
        {
            var user = _unitOfWork.Repository<User>()
                .GetQueryable()
                .FirstOrDefault(u => u.Username == request.Username);

            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedException("Invalid username or password.");
            }

            var jwtToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken(ipAddress);

            refreshToken.UserId = user.Id;
            await _unitOfWork.Repository<RefreshToken>().AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new LoginResponse
            {
                Username = user.Username,
                Role = user.Role,
                Token = jwtToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<LoginResponse> RefreshTokenAsync(TokenRequest request, string ipAddress, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                throw new UnauthorizedException("Refresh token is required.");
            }

            var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
            var refreshToken = refreshTokenRepo.GetQueryable()
                .FirstOrDefault(t => t.Token == request.RefreshToken);

            if (refreshToken == null)
            {
                throw new UnauthorizedException("Invalid refresh token.");
            }

            if (!refreshToken.IsActive)
            {
                throw new UnauthorizedException("Inactive, expired, or revoked refresh token.");
            }

            var user = await _unitOfWork.Repository<User>().GetByIdAsync(refreshToken.UserId, cancellationToken);
            if (user == null)
            {
                throw new UnauthorizedException("User not found.");
            }

            // Rotate tokens: create new refresh token and revoke old one
            var newRefreshToken = _tokenService.GenerateRefreshToken(ipAddress);
            newRefreshToken.UserId = user.Id;

            refreshToken.RevokedOn = _dateTimeProvider.UtcNow;
            refreshToken.RevokedByIp = ipAddress;
            refreshToken.ReplacedByToken = newRefreshToken.Token;

            refreshTokenRepo.Update(refreshToken);
            await refreshTokenRepo.AddAsync(newRefreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var jwtToken = _tokenService.GenerateAccessToken(user);

            return new LoginResponse
            {
                Username = user.Username,
                Role = user.Role,
                Token = jwtToken,
                RefreshToken = newRefreshToken.Token
            };
        }

        public async Task RevokeTokenAsync(string token, string ipAddress, CancellationToken cancellationToken = default)
        {
            var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
            var refreshToken = refreshTokenRepo.GetQueryable()
                .FirstOrDefault(t => t.Token == token);

            if (refreshToken == null || !refreshToken.IsActive)
            {
                throw new UnauthorizedException("Token is invalid or already inactive.");
            }

            refreshToken.RevokedOn = _dateTimeProvider.UtcNow;
            refreshToken.RevokedByIp = ipAddress;

            refreshTokenRepo.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

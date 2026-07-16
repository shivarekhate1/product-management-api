using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Domain.Entities;
using Domain.Exceptions;
using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Services;

namespace Application.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<User>> _mockUserRepo;
        private readonly Mock<IRepository<RefreshToken>> _mockTokenRepo;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<ITokenService> _mockTokenService;
        private readonly Mock<IDateTimeProvider> _mockDateTimeProvider;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockUserRepo = new Mock<IRepository<User>>();
            _mockTokenRepo = new Mock<IRepository<RefreshToken>>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockTokenService = new Mock<ITokenService>();
            _mockDateTimeProvider = new Mock<IDateTimeProvider>();

            _mockUow.Setup(x => x.Repository<User>()).Returns(_mockUserRepo.Object);
            _mockUow.Setup(x => x.Repository<RefreshToken>()).Returns(_mockTokenRepo.Object);

            _service = new AuthService(
                _mockUow.Object,
                _mockPasswordHasher.Object,
                _mockTokenService.Object,
                _mockDateTimeProvider.Object);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var username = "testuser";
            var password = "password123";
            var ipAddress = "127.0.0.1";
            var user = new User { Id = 1, Username = username, PasswordHash = "hashed_pass", Role = "User" };

            var users = new List<User> { user }.AsQueryable();
            _mockUserRepo.Setup(r => r.GetQueryable()).Returns(users);
            _mockPasswordHasher.Setup(h => h.VerifyPassword(password, user.PasswordHash)).Returns(true);
            _mockTokenService.Setup(s => s.GenerateAccessToken(user)).Returns("access_token_jwt");
            _mockTokenService.Setup(s => s.GenerateRefreshToken(ipAddress))
                .Returns(new RefreshToken { Token = "refresh_token_string", ExpiresOn = DateTime.UtcNow.AddDays(7) });

            // Act
            var result = await _service.LoginAsync(new LoginRequest { Username = username, Password = password }, ipAddress, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(username, result.Username);
            Assert.Equal("access_token_jwt", result.Token);
            Assert.Equal("refresh_token_string", result.RefreshToken);
            _mockTokenRepo.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
            _mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidPassword_ThrowsUnauthorizedException()
        {
            // Arrange
            var username = "testuser";
            var password = "wrong_password";
            var user = new User { Id = 1, Username = username, PasswordHash = "hashed_pass", Role = "User" };

            var users = new List<User> { user }.AsQueryable();
            _mockUserRepo.Setup(r => r.GetQueryable()).Returns(users);
            _mockPasswordHasher.Setup(h => h.VerifyPassword(password, user.PasswordHash)).Returns(false);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedException>(() => 
                _service.LoginAsync(new LoginRequest { Username = username, Password = password }, "127.0.0.1", CancellationToken.None));
        }
    }
}

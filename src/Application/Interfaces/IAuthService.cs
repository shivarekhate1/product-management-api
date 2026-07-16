using System.Threading;
using System.Threading.Tasks;
using Application.DTOs.Auth;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, string ipAddress, CancellationToken cancellationToken = default);
        Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
        Task<LoginResponse> RefreshTokenAsync(TokenRequest request, string ipAddress, CancellationToken cancellationToken = default);
        Task RevokeTokenAsync(string token, string ipAddress, CancellationToken cancellationToken = default);
    }
}

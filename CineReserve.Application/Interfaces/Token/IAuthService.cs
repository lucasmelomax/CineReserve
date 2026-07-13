

using CineReserve.Application.DTOs.Auth;

namespace CineReserve.Application.Interfaces.Token
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request, CancellationToken ct);
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request, CancellationToken ct);
    }
}

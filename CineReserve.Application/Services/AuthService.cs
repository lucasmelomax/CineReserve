

using CineReserve.Application.DTOs.Auth;
using CineReserve.Application.Interfaces.Token;
using CineReserve.Domain.Models;

namespace CineReserve.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserTokenRepositories _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUserTokenRepositories userRepository,IPasswordHasher passwordHasher,ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request,CancellationToken ct)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email, ct);

            if (existing != null)throw new ArgumentException("Usuário já existe");

            var hash = _passwordHasher.Hash(request.Password);

            var user = new User(request.Email, hash);

            await _userRepository.AddAsync(user, ct);

            var token = _tokenService.GenerateToken(user);

            return new AuthResponseDTO
            {
                Token = token,
                Email = user.Email
            };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request,CancellationToken ct)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null) throw new ArgumentException("Usuário inválido");

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash)) throw new UnauthorizedAccessException("Senha inválida");

            var token = _tokenService.GenerateToken(user);

            return new AuthResponseDTO
            {
                Token = token,
                Email = user.Email
            };
        }
    }
}
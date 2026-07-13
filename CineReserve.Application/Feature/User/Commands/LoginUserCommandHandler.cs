
using CineReserve.Application.DTOs.Auth;
using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.Token;
using MediatR;

namespace CineReserve.Application.Feature.User.Commands
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDTO>
    {
        private readonly IUnitOfWork _uow;
        private readonly IAuthService _authService;

        public LoginUserCommandHandler(IUnitOfWork uow, IAuthService authService)
        {
            _uow = uow;
            _authService = authService;
        }

        public async Task<AuthResponseDTO> Handle(LoginUserCommand request, CancellationToken ct)
        {
            var response = await _authService.LoginAsync(request.LoginDto, ct);

            await _uow.SaveChangesAsync(ct);

            return response;
        }
    }
}

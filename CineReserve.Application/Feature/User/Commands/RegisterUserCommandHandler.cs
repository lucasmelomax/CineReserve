
using CineReserve.Application.DTOs.Auth;
using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.Token;
using MediatR;

namespace CineReserve.Application.Feature.User.Commands
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDTO>
    {
        private readonly IUnitOfWork _uow;
        private readonly IAuthService _authService;

        public RegisterUserCommandHandler(IUnitOfWork uow, IAuthService authService)
        {
            _uow = uow;
            _authService = authService;
        }

        public async Task<AuthResponseDTO> Handle(RegisterUserCommand request, CancellationToken ct)
        {

            var response = await _authService.RegisterAsync(request.RegisterDto, ct);

            await _uow.SaveChangesAsync(ct);

            return response;
        }
    }
}

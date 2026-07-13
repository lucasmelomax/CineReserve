
using CineReserve.Application.DTOs.Auth;
using MediatR;

namespace CineReserve.Application.Feature.User.Commands
{
    public class RegisterUserCommand : IRequest<AuthResponseDTO>
    {
        public RegisterRequestDTO RegisterDto { get; }

        public RegisterUserCommand(RegisterRequestDTO registerDto)
        {
            RegisterDto = registerDto;
        }
    }
}

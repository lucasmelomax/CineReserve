
using CineReserve.Application.DTOs.Auth;
using MediatR;

namespace CineReserve.Application.Feature.User.Commands
{
    public class LoginUserCommand : IRequest<AuthResponseDTO>
    {
        public LoginRequestDTO LoginDto { get; }

        public LoginUserCommand(LoginRequestDTO loginDto)
        {
            LoginDto = loginDto;
        }
    }
}

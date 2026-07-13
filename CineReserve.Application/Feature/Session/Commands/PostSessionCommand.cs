
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Session.Commands
{
    public record PostSessionCommand(SessionDTO sessionDTO) : IRequest<SessionDTO>
    {
    }
}


using MediatR;

namespace CineReserve.Application.Feature.Session.Commands
{
    public record DeleteSessionCommand(Guid id) : IRequest<bool>
    {
    }
}



using MediatR;

namespace CineReserve.Application.Feature.Room.Commands
{
    public record DeleteRoomCommand(Guid id) : IRequest<bool>
    {
    }
}

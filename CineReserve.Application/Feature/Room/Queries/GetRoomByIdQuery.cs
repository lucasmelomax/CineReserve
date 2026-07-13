

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Room.Queries
{
    public record GetRoomByIdQuery(Guid id) : IRequest<RoomDTO>
    {
    }
}

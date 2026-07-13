
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Room.Queries
{
    public record GetRoomByCinemaQuery(Guid id) : IRequest<IEnumerable<RoomDTO>>
    {
    }
}

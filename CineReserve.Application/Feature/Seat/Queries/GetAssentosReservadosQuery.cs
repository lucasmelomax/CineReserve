
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public record GetAssentosReservadosQuery(Guid sessionId) : IRequest<IEnumerable<SeatDTO>>
    {
    }
}


using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public record GetAssentosDisponiveisQuery(Guid sessionId) : IRequest<IEnumerable<SeatDTO>>
    {
    }
}

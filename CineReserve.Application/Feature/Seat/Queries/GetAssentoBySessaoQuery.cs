
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public record GetAssentoBySessaoQuery(Guid sessionId) : IRequest<IEnumerable<SeatDTO>>
    {
    }
}

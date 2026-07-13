
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Session.Queries
{
    public record GetSessionByCinemaQuery(Guid id) : IRequest<IEnumerable<SessionDTO>>
    {
    }
}

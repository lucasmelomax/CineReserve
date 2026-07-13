
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Session.Queries
{
    public record GetSessionByIdQuery(Guid id) : IRequest<SessionDTO>
    {
    }
}

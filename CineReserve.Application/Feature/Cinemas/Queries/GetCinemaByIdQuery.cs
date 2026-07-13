
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Queries
{
    public record GetCinemaByIdQuery(Guid id) : IRequest<CinemaDTO>
    {
    }
}

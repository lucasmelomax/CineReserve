
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Queries
{
    public record GetAllCinemasQuery() : IRequest<IEnumerable<CinemaDTO>>
    {
    }
}

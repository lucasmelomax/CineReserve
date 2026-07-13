

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.Movie
{
    public record GetAllMoviesQuery() : IRequest<IEnumerable<MovieDTO>>
    {
    }
}

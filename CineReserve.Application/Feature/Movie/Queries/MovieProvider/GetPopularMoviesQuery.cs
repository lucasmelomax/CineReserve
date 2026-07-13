using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public record GetPopularMoviesQuery() : IRequest<IEnumerable<MovieDTO>>
    {
    }
}

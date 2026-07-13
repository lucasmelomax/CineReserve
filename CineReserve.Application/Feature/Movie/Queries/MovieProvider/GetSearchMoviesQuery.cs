using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public record GetSearchMoviesQuery(string filme) : IRequest<IEnumerable<MovieDTO>>
    {
    }
}

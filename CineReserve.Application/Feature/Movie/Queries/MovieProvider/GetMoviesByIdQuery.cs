using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public record GetMoviesByIdQuery(int id) : IRequest<MovieDTO>
    {
    }
}

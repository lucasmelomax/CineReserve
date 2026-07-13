

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.Movie
{
    public record GetMovieByExternalIdQuery(int id) : IRequest<MovieDTO>
    {
    }
}

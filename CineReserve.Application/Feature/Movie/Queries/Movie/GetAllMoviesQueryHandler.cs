

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.Movie
{
    public class GetAllMoviesQueryHandler : IRequestHandler<GetAllMoviesQuery, IEnumerable<MovieDTO>>
    {
        private readonly IMovieService _movieService;

        public GetAllMoviesQueryHandler(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IEnumerable<MovieDTO>> Handle(GetAllMoviesQuery request, CancellationToken cancellationToken)
        {
            var filmes = await _movieService.GetAll();
            return filmes;
        }
    }
}

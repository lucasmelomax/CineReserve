using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public class GetPopularMoviesQueryHandler : IRequestHandler<GetPopularMoviesQuery, IEnumerable<MovieDTO>>
    {

        private readonly IMovieProvider _movieProvider;

        public GetPopularMoviesQueryHandler(IMovieProvider movieProvider)
        {
            _movieProvider = movieProvider;
        }
        public async Task<IEnumerable<MovieDTO>> Handle(GetPopularMoviesQuery request, CancellationToken ct)
        {
            return await _movieProvider.GetPopularMoviesAsync();
        }
    }
}

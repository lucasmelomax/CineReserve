using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public class GetSearchMoviesQueryHandler : IRequestHandler<GetSearchMoviesQuery, IEnumerable<MovieDTO>>
    {
        private readonly IMovieProvider _movieProvider;

        public GetSearchMoviesQueryHandler(IMovieProvider movieProvider)
        {
            _movieProvider = movieProvider;
        }

        public async Task<IEnumerable<MovieDTO>> Handle(GetSearchMoviesQuery request, CancellationToken cancellationToken)
        {
            return await _movieProvider.SearchMoviesAsync(request.filme);
        }
    }
}

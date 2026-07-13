using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.MovieProvider
{
    public class GetMoviesByIdQueryHandler : IRequestHandler<GetMoviesByIdQuery, MovieDTO>
    {
        private readonly IMovieProvider _movieProvider;

        public GetMoviesByIdQueryHandler(IMovieProvider movieProvider)
        {
            _movieProvider = movieProvider;
        }

        public async Task<MovieDTO?> Handle(GetMoviesByIdQuery request, CancellationToken ct)
        {
            var filme = await _movieProvider.GetMovieByIdAsync(request.id);

            return filme;
        }
    }
}

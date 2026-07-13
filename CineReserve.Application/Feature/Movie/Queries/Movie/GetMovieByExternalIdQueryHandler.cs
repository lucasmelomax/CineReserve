
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Queries.Movie
{
    public class GetMovieByExternalIdQueryHandler : IRequestHandler<GetMovieByExternalIdQuery, MovieDTO>
    {
        private readonly IMovieService _movieService;

        public GetMovieByExternalIdQueryHandler(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<MovieDTO> Handle(GetMovieByExternalIdQuery request, CancellationToken cancellationToken)
        {
            if (request.id <= 0) throw new ArgumentException("Id invalido.");
            var filme = await _movieService.GetByExternalId(request.id);
            return filme;
        }
    }
}

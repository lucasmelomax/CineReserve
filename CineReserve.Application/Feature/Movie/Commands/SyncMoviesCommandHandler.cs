

using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Movie.Commands
{
    public class SyncMoviesCommandHandler : IRequestHandler<SyncMoviesCommand, Unit>
    {
        private readonly IMovieService _movieService;
        private readonly IUnitOfWork _uow;
        public SyncMoviesCommandHandler(IMovieService movieService, IUnitOfWork uow)
        {
            _movieService = movieService;
            _uow = uow;
        }
        public async Task<Unit> Handle(SyncMoviesCommand request, CancellationToken ct)
        {
            await _movieService.SyncPopularMovies();
            await _uow.SaveChangesAsync();
            return Unit.Value;
        }
    }
}

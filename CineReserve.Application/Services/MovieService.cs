
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMovieProvider _movieProvider;

        public MovieService(IMovieRepository movieRepository, IMovieProvider movieProvider)
        {
            _movieRepository = movieRepository;
            _movieProvider = movieProvider;
        }

        public async Task SyncPopularMovies()
        {
            var movies = await _movieProvider.GetPopularMoviesAsync();

            foreach (var movieDto in movies)
            {
                var exists = await _movieRepository
                    .GetByExternalId(movieDto.ExternalId);

                if (exists is not null)
                    continue;

                var movie = new Movie(
                    movieDto.ExternalId,
                    movieDto.Title,
                    movieDto.Overview,
                    movieDto.PosterUrl,
                    movieDto.DurationMinutes);

                await _movieRepository.Add(movie);
            }
        }
        public async Task<IEnumerable<MovieDTO>> GetAll()
        {
            var movie = await _movieRepository.GetAll();
            if (movie == null) throw new KeyNotFoundException("Filmes inválidos.");

            return movie.Select(c => new MovieDTO
            {
                Id = c.Id,
                ExternalId = c.ExternalId,
                Title = c.Title,
                Overview = c.Overview,
                PosterUrl = c.PosterUrl,
                DurationMinutes = c.DurationMinutes
            });
        }

        public async Task<MovieDTO> GetByExternalId(int externalId)
        {
            var movie = await _movieRepository.GetByExternalId(externalId);
            if (movie == null) throw new KeyNotFoundException("Filmes inválidos.");

            return new MovieDTO
            {
                ExternalId = movie.ExternalId,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl = movie.PosterUrl,
                DurationMinutes = movie.DurationMinutes
            };
        }
    }
}

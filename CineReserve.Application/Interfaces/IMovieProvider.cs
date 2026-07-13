

using CineReserve.Application.DTOs;

namespace CineReserve.Application.Interfaces
{
    public interface IMovieProvider
    {
        Task<IEnumerable<MovieDTO>> GetPopularMoviesAsync();
        Task<MovieDTO?> GetMovieByIdAsync(int movieId);
        Task<IEnumerable<MovieDTO>> SearchMoviesAsync(string title);
    }
}

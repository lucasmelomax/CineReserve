

using CineReserve.Application.DTOs;


namespace CineReserve.Application.Interfaces
{
    public interface IMovieService
    {
        Task<MovieDTO> GetByExternalId(int externalId);

        Task SyncPopularMovies();

        Task<IEnumerable<MovieDTO>> GetAll();
    }
}

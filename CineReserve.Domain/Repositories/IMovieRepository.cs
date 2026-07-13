
using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface IMovieRepository
    {
        Task<Movie> GetByExternalId(int externalId);

        Task Add(Movie movie);

        Task<IEnumerable<Movie>> GetAll();
    }
}

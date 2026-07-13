

using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface ICinemaRepository
    {
        Task<IEnumerable<Cinema>> GetAll();
        Task<Cinema> GetById(Guid id);
        Task Add(Cinema cinema);

    }
}

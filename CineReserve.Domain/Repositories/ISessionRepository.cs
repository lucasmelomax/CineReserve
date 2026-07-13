

using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetAllByCinema(Guid id);
        Task<Session> GetById(Guid id);
        Task Add(Session session);
        Task Delete(Guid id);
    }
}

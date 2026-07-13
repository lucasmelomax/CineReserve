
using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface ISeatRepository
    {
        Task Add(Seat seat);
        Task<Seat?> GetById(Guid id);
        Task<IEnumerable<Seat>> GetSeatsBySession(Guid sessionId);
        Task<IEnumerable<Seat>> GetAvailableSeatsBySession(Guid sessionId);
        Task<IEnumerable<Seat>> GetReservedSeatsBySession(Guid sessionId);

    }
}

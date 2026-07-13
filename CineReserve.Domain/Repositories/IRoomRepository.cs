
using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllRoomsByCinema(Guid id);
        Task<Room> GetById(Guid id);
        Task Add(Room room);
        Task Delete(Guid id);
    }
}

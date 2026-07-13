

using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserById(Guid id);
        Task<IEnumerable<User>> GetAll();
    }
}
